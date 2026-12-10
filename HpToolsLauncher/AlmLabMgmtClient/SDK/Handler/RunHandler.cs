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

using FTL.AlmLab.SDK.Interface;
using FTL.AlmLab.SDK.Request;
using FTL.AlmLab.SDK.Util;
using System.Threading.Tasks;

namespace FTL.AlmLab.SDK.Handler
{
    public abstract class RunHandler(IClient client, string entityId) : HandlerBase(client, entityId)
    {
        protected abstract string StartSuffix { get; }

        public abstract string NameSuffix { get; }

        public async Task<Response> Start(string duration, string envConfigId)
        {
            return await new StartRunEntityRequest(_client, StartSuffix, _entityId, duration, envConfigId).Execute();
        }

        public async Task<string> ReportUrl(Args args)
        {
            return await new AlmRunReportUrlBuilder().Build(_client, args.Domain, args.Project, _runId);
        }

        public RunResponse GetRunResponse(Response response)
        {
            RunResponse res = new();
            res.Initialize(response);

            return res;
        }
    }
}
