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

using FTL.AlmLab.Result.Model;
using FTL.AlmLab.SDK;
using FTL.AlmLab.SDK.Handler;
using FTL.AlmLab.SDK.Interface;
using FTL.AlmLab.SDK.Request;
using FTL.AlmLab.SDK.Util;
using HpToolsLauncher.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace FTL.AlmLab.Result
{
    public abstract class Publisher(IClient client, string entityId, string runId, string nameSuffix, EntityType entityType) : HandlerBase(client, entityId, runId)
    {
        protected readonly string _nameSuffix = nameSuffix;
        protected readonly EntityType _entityType = entityType;

        public async Task<TestSuites> Publish(string url, string domain, string project)
        {
            TestSuites testSuites = null;
            GetRequestBase testSetRunsRequest = GetRunEntityTestSetRunsRequest(_client, _runId);
            Response response = await testSetRunsRequest.Execute();
            var testInstanceRun = GetTestInstanceRun(response);
            string entityName = await GetEntityName();
            if (testInstanceRun?.Any() == true)
            {
                testSuites = new JUnitParser(_entityId, _entityType).ToModel(testInstanceRun, entityName, url, domain, project);
            }

            return testSuites;
        }

        protected async Task<Response> GetRunEntityName()
        {
            return await new GetRunEntityNameRequest(_client, _nameSuffix).Execute();
        }

        protected IList<IDictionary<string, string>> GetTestInstanceRun(Response response)
        {
            IList<IDictionary<string, string>> ret = null;
            try
            {
                if (!response.Data.IsNullOrWhiteSpace())
                {
                    ret = Xml.ToEntities($"{response}");
                }

                if (ret.IsNullOrEmpty())
                {
                    _logger.LogInfo($"Parse TestInstanceRuns from response XML got no result. Response: {response}");
                }
            }
            catch (ThreadInterruptedException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to parse TestInstanceRuns response XML. Exception: {ex.Message}, XML: {response}");
            }

            return ret;
        }

        protected abstract GetRequestBase GetRunEntityTestSetRunsRequest(IClient client, string runId);
        protected abstract Task<string> GetEntityName();
    }
}