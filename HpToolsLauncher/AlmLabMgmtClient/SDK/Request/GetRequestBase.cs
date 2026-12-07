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
using FTL.ALMLab.SDK.Util;
using System.Threading.Tasks;

namespace FTL.ALMLab.SDK.Request
{
    public abstract class GetRequestBase(IClient client) : RequestBase(client)
    {
        protected virtual string QueryString => null;

        public async override Task<Response> Perform(bool logRequestUrl = true)
        {
            return await _client.HttpGet(
                    Url,
                    Headers,
                    ResourceAccessLevel.PROTECTED,
                    QueryString,
                    logRequestUrl);
        }
    }
}