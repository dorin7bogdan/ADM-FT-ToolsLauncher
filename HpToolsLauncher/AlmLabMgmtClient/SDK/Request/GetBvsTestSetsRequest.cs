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
    public class GetBvsTestSetsRequest(IClient client, string bvsId) : GetRequestBase(client)
    {
        private const string PROCEDURE_TESTSETS = "procedure-testsets";

        protected override string Suffix => PROCEDURE_TESTSETS;
        protected override string QueryString => $"query={{parent-id[{bvsId}]}}&fields=cycle-id&page-size=max";
    }
}
