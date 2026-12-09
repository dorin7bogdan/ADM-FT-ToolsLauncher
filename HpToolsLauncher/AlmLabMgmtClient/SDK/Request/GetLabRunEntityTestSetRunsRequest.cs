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
using System.Net;

namespace FTL.ALMLab.SDK.Request
{
    using C = Constants;
    public class GetLabRunEntityTestSetRunsRequest(IClient client, string runId, EntityType entityType) : GetRequestBase(client)
    {
        private const string PROCEDURE_TESTSET_INSTANCE_RUNS = "procedure-testset-instance-runs";
        private readonly string _testSetIdField = entityType == EntityType.BVS ? ",testset-id" : string.Empty;

        protected override string Suffix => PROCEDURE_TESTSET_INSTANCE_RUNS;

        protected override string QueryString => $"query={{procedure-run[{runId}]}}&page-size=2000&fields=test-subtype,start-exec-time,test-config-name,duration,start-exec-date,testset-name{_testSetIdField},testcycl-id,status,run-id";

        // It's pretty weird that in 1260 p1 the xml header should be provided. Otherwise the server would generate wrong query sql.
        protected override WebHeaderCollection Headers =>
            new()
            {
                { HttpRequestHeader.ContentType, C.APP_XML },
                { HttpRequestHeader.Accept, C.APP_XML }
            };

}
}