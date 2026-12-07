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

using FTL.ALMLab.SDK.Interface;
using FTL.ALMLab.SDK.Request;

namespace FTL.ALMLab.SDK.Handler
{
    public class StopRunHandler(IClient client, string runId) : HandlerBase(client, null, runId)
    {
        public Response Stop()
        {
            return new StopEntityRequest(_client, _runId).Execute().Result;
        }
    }
}
