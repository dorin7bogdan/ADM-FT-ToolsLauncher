/*
 * MIT License https://github.com/MicroFocus/ADM-FT-ToolsLauncher/blob/latest/LICENSE.txt
 *
 * Copyright 2016-2026 Open Text
 *
 * The only warranties for products and services of Open Text and its affiliates and licensors ("Open Text") are as may be set forth in the express warranty statements accompanying such products and services.
 * Nothing herein should be construed as constituting an additional warranty.
 * Open Text shall not be liable for technical or editorial errors or omissions contained herein. 
 * The information contained herein is subject to change without notice.
 */

using FTL.AlmLab.Result;
using FTL.AlmLab.Result.Model;
using FTL.AlmLab.SDK.Auth;
using FTL.AlmLab.SDK.Factory;
using FTL.AlmLab.SDK.Handler;
using FTL.AlmLab.SDK.Interface;
using FTL.AlmLab.SDK.Request;
using FTL.AlmLab.SDK.Util;
using HpToolsLauncher.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace FTL.AlmLab.SDK
{
    using C = Constants;
    public class RunManager(RestClient client, Args args, string fullPathRptLink = null)
    {
        public event EventHandler<string> RunIdGenerated;

        private readonly StopRunHandler _stopRunHandler = null;
        private readonly RunHandler _runHandler = new RunHandlerFactory().Create(client, args.EntityId, args.EntityType);
        private readonly PollHandler _pollHandler = new PollHandlerFactory().Create(client, args.EntityId);
        private bool isRunning = false;
        private bool isPolling = false;
        private bool isLoggedIn = false;
        private readonly ILogger logger = client.Logger;
        private string reportUrl;

        public bool IsRunning => isRunning;
        public bool IsPolling => isPolling;

        private void OnRunIdGenerated(string runId)
        {
            RunIdGenerated?.Invoke(this, runId);
        }

        public bool Login4Stop()
        {
            var authHandler = AuthManager.Instance;
            isLoggedIn = authHandler.Authenticate(client).Result;
            return isLoggedIn;
        }

        public async Task<TestSuites> Execute()
        {
            TestSuites res = null;
            isRunning = true;
            var authHandler = AuthManager.Instance;
            isLoggedIn = await authHandler.Authenticate(client);
            if (isLoggedIn)
            {
                if (await IsValidBvsOrTestSet() && await Start())
                {
                    isPolling = true;
                    if (await _pollHandler.Poll())
                    {
                        var publisher = new LabPublisher(client, args.EntityId, _runHandler.RunId, _runHandler.NameSuffix, args.EntityType);
                        res = await publisher.Publish(args.ServerUrl, args.Domain, args.Project);
                        AddRunReportUrl(res);
                    }
                    isPolling = false;
                }
                await authHandler.Logout(client);
                isLoggedIn = false;
            }
            isRunning = false;

            return res;
        }

        private async Task<bool> Start()
        {
            bool ok = false;
            Response res = await _runHandler.Start(
                            args.Duration,
                            args.EnvConfigId);
            if (IsOK(res))
            {
                RunResponse runResponse = _runHandler.GetRunResponse(res);
                ok = runResponse.HasSucceeded;
                if (ok)
                    SetRunId(runResponse);
                else if (!runResponse.Info.IsNullOrWhiteSpace())
                    await logger.LogError($"ALM timeslot response: {runResponse.Info}");
            }
            //_logger.Info($"{res.Data}");
            await LogReportUrl(ok);
            return ok;
        }

        private async Task LogReportUrl(bool hasSucceeded)
        {
            if (hasSucceeded)
            {
                reportUrl = await _runHandler.ReportUrl(args);
                await logger.LogInfo($"{args.EntityType} run report for run id {_runHandler.RunId} is at: {reportUrl}");
                try
                {
                    using StreamWriter file = new(fullPathRptLink, false);
                    await file.WriteLineAsync("[InternetShortcut]");
                    await file.WriteLineAsync($"URL={reportUrl}");
                    await logger.LogInfo($"Created the report URL file [{fullPathRptLink}].");
                }
                catch (ThreadInterruptedException)
                {
                    throw;
                }
                catch (Exception e)
                {
                    await logger.LogError(e.Message);
                }
            }
            else
            {
                string errMsg = $"Failed to prepare a timeslot for {args.EntityType} ID: {args.EntityId} in {args.Domain}/{args.Project}.";
                string note = "Note: You can run only functional test sets and build verification suites using this task. Check to make sure that the configured ID is valid (and that it is not a performance test ID).";
                await logger.LogError($"{errMsg}{Environment.NewLine}{note}");
            }
        }

        private void AddRunReportUrl(TestSuites suites)
        {
            if (suites == null || reportUrl.IsNullOrWhiteSpace())
                return;

            foreach (TestSuite suite in suites.ListOfTestSuites)
            {
                foreach (TestCase testCase in suite.ListOfTestCases)
                {
                    testCase.ListOfSystemOuts.Add($"ALM Lab run report: {reportUrl}");
                }
            }
        }

        private void SetRunId(RunResponse runResponse)
        {
            string runId = runResponse.RunId;
            if (runId.IsNullOrWhiteSpace())
            {
                logger.LogError(C.NO_RUN_ID).Wait();
                throw new AlmLabException(C.NO_RUN_ID);
            }
            else
            {
                _runHandler.SetRunId(runId);
                _pollHandler.SetRunId(runId);
                OnRunIdGenerated(runId);
            }
        }

        private bool IsOK(Response response)
        {
            bool ok = false;
            if (response.IsOK)
            {
                logger.LogInfo($"Executing {args.EntityType} ID: {args.EntityId} in {args.Domain}/{args.Project}");
                ok = true;
            }
            else
            {
                if (response.Error.IsNullOrWhiteSpace())
                    logger.LogError($"Failed to execute {args.EntityType} ID: {args.EntityId}, ALM Server URL: {args.ServerUrl} (Response: {response.StatusCode}");
                else
                    logger.LogError($"Failed to start {args.EntityType} ID: {args.EntityId}, ALM Server URL: {args.ServerUrl} (Error: {response.Error})");
            }
            return ok;
        }

        public bool Stop()
        {
            if (_stopRunHandler != null)
            {
                try
                {
                    logger.LogInfo("Stopping run...").Wait();
                    var res = _stopRunHandler.Stop();
                    if (isLoggedIn)
                    {
                        logger.LogInfo("Trying to logout...").Wait();
                        AuthManager.Instance.Logout(client).Wait();
                        isLoggedIn = false;
                    }
                    if (res.IsOK)
                    {
                        return true;
                    }
                    logger.LogError($"{res.StatusCode}: {res.Error}");
                }
                catch (Exception e)
                {
                    logger.LogError(e.Message).Wait();
                }
                isRunning = false;
                isPolling = false;
            }
            return false;
        }

        private async Task<bool> HasTestInstances()
        {
            var res = await new GetTestInstancesRequest(client, args.EntityId).Execute();
            bool ok = res.IsOK && Xml.HasResults(res.Data);
            if (!ok)
                await logger.LogError($"The {C.TESTSET} {args.EntityId} is empty!");

            return ok;
        }

        private async Task<bool> IsExistingTestSet()
        {
            var res = await new GetTestSetRequest(client, args.EntityId).Execute();
            return res.IsOK && Xml.HasResults(res.Data);
        }

        private async Task<bool> IsExistingBvs()
        {
            var res = await new GetBvsRequest(client, args.EntityId).Execute();
            return res.IsOK && Xml.HasResults(res.Data);
        }
        private async Task<bool> IsValidBvsOrTestSet()
        {
            if (args.EntityType == EntityType.BVS)
            {
                if (await IsExistingBvs())
                {
                    return await IsValidBvs();
                }
                else
                {
                    await logger.LogError($"No {C.BUILD_VERIF_SUITE} could be found by ID {args.EntityId}.");
                }
            }
            else
            {
                if (await IsExistingTestSet())
                {
                    return await HasTestInstances();
                }
                else
                {
                    await logger.LogError($"No {C.TESTSET} of functional type could be found by ID {args.EntityId}.\nNote: You can run only functional test sets and build verification suites using this task. Check to make sure that the configured ID is valid (and that it is not a performance test ID).");
                }
            }
            return false;
        }

        private async Task<IList<int>> GetBvsTestSetsIds()
        {
            Response res = await new GetBvsTestSetsRequest(client, args.EntityId).Execute();
            IList<int> ids = [];

            if (res == null || !res.IsOK || res.Data == null)
            {
                return ids;
            }

            return Xml.GetTestSetIds(res.ToString());
        }

        private async Task<bool> IsValidBvs()
        {
            var testSetIds = await GetBvsTestSetsIds();
            bool ok = testSetIds.Any();
            if (ok)
            {
                var res = await new GetTestInstancesRequest(client, testSetIds).Execute();
                var nonEmptyTestSetIds = Xml.GetTestSetIds(res.ToString());
                var emptyTestSetIds = nonEmptyTestSetIds.Any() ? testSetIds.Except(nonEmptyTestSetIds) : testSetIds;
                if (emptyTestSetIds.Any())
                {
                    await logger.LogError($"The {C.BUILD_VERIF_SUITE} {args.EntityId} is invalid. The following TestSets are empty: {string.Join(C.COMMA, emptyTestSetIds)}.");
                    ok = false;
                }
            }
            else
            {
                await logger.LogError($"The {C.BUILD_VERIF_SUITE} {args.EntityId} is empty!");
            }
            return ok;
        }
    }
}
