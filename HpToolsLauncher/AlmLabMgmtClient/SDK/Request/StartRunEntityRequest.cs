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
using HpToolsLauncher.Common;
using System.Collections.Generic;

namespace FTL.ALMLab.SDK.Request
{
    public class StartRunEntityRequest(IClient client, string suffix, string runId, string duration, string envConfigId) : PostRequest(client, runId)
    {
        private const string DURATION = "duration";
        private const string VUDS_MODE = "vudsMode";
        private const string RESERVATION_ID = "reservationId";
        private const string MINUS_ONE = "-1";
        private const string VALUE_SET_ID = "valueSetId";

        private readonly string _duration = duration;
        private readonly string _suffix = suffix;
        private readonly string _envConfigId = envConfigId;

        protected override IList<KeyValuePair<string, string>> DataFields => GetDataFields();

        private IList<KeyValuePair<string, string>> GetDataFields()
        {
            List<KeyValuePair<string, string>> fields =
            [
                new(DURATION, _duration),
                new(VUDS_MODE, bool.FalseString.ToLower()),
                new(RESERVATION_ID, MINUS_ONE)
            ];
            if (!_envConfigId.IsNullOrWhiteSpace())
            {
                fields.Add(new(VALUE_SET_ID, _envConfigId));
            }

            return fields;
        }

        protected override string Suffix => _suffix;

    }
}