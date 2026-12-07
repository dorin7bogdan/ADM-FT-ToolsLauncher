/*
 * MIT License https://github.com/MicroFocus/ADM-FT-ToolsLauncher/blob/latest/LICENSE.txt
 *
 * Copyright 2016-2026 Open Text
 *
 * The only warranties for products and services of Open Text and its affiliates and licensors ("Open Text") are as may be set forth in the express warranty statements accompanying such products and services.
 * Nothing herein should be construed as constituting an additional warranty.
 * Open Text shall not be liable for technical or editorial errors or omissions contained herein. 
 * The information contained herein is subject to change without notice.
 *
 * 
 */

using FTL.ALMLab.SDK.Interface;
using System.Threading;
using System.Threading.Tasks;

namespace FTL.ALMLab.SDK.Handler
{
    public abstract class PollHandler(IClient client, string entityId) : HandlerBase(client, entityId)
    {
        private readonly int _interval = 5000; // milliseconds

        public async Task<bool> Poll()
        {
            await _logger.LogInfo($"Start Polling... Run ID: {_runId}");
            return await DoPoll();
        }

        protected virtual async Task<bool> DoPoll()
        {
            bool ok = false, logRequestUrl = true;

            int failures = 0;
            while (failures < 3)
            {
                var res = await GetResponse(logRequestUrl);
                if (res.IsOK)
                {
                    await LogProgress(logRequestUrl);
                    if (IsFinished(res))
                    {
                        ok = true;
                        LogRunEntityResults(await GetRunEntityResultsResponse());
                        break;
                    }
                    else
                    {
                        if (logRequestUrl)
                            await _logger.ShowProgress();
                        logRequestUrl = false;
                    }
                }
                else
                {
                    LogPollingError(res);
                    ++failures;
                }
                Thread.Sleep(_interval);
            }

            return ok;
        }

        protected abstract Task<Response> GetRunEntityResultsResponse();

        protected abstract bool LogRunEntityResults(Response response);

        protected abstract bool IsFinished(Response response);

        protected abstract Task<Response> GetResponse(bool logRequestUrl);

        protected void LogPollingError(Response res)
        {
            string err = "Polling try failed. ";
            if (res.StatusCode != null)
            {
                err += $"Status code: {res.StatusCode}, ";
            }
            err += $"Error: {res.Error ?? "Not Available"}";
            _logger.LogError(err);
        }

        protected abstract Task LogProgress(bool logRequestUrl);

    }
}