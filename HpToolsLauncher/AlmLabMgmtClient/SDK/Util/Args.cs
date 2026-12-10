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

namespace FTL.AlmLab.SDK.Util
{
    public enum EntityType
    {
        TestSet,
        BVS
    }

    public class Args
    {
        public Credentials Credentials { get; internal set; }
        public string ServerUrl { get; internal set; }
        public string ClientType { get; internal set; }
        public EntityType EntityType { get; internal set; }
        public string EntityId { get; internal set; }
        public string Domain { get; internal set; }
        public string Project { get; internal set; }
        public string Duration { get; internal set; }
        public string EnvConfigId { get; internal set; }
    }
}