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

namespace FTL.AlmLab.SDK.Request
{
    public class GetBvsRequest : GetRequestBase
    {
        private readonly string _bvsId;
        private const string PROCEDURES = "procedures";

        public GetBvsRequest(IClient client, string bvsId) : base(client)
        {
            _bvsId = bvsId;
        }

        protected override string Suffix => PROCEDURES;
        protected override string QueryString => $"query={{id[{_bvsId}]}}&fields=id,name&page-size=1";
    }
}
