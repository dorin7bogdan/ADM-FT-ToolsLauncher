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
using HpToolsLauncher.Common;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FTL.ALMLab.SDK.Request
{
    using C = Constants;
    public abstract class PostRequestBase(IClient client) : RequestBase(client)
    {
        protected override WebHeaderCollection Headers =>
            new()
            {
                { HttpRequestHeader.ContentType, C.APP_XML },
                { HttpRequestHeader.Accept, C.APP_XML },
                { X_XSRF_TOKEN, _client.XsrfTokenValue }
            };

        public async override Task<Response> Perform(bool logRequestUrl = true)
        {
            return await _client.HttpPost(
                    Url,
                    Headers,
                    GetXmlData(),
                    ResourceAccessLevel.PROTECTED,
                    logRequestUrl);
        }

        private string GetXmlData()
        {
            StringBuilder builder = new("<Entity><Fields>");
            foreach (KeyValuePair<string, string> pair in DataFields)
            {
                builder.Append($"<Field Name=\"{pair.Key}\"><Value>{pair.Value}</Value></Field>");
            }
            return builder.Append("</Fields></Entity>").ToString();
        }

        protected virtual IList<KeyValuePair<string, string>> DataFields => [];
    }
}