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
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace FTL.ALMLab.SDK.Util
{
    public class ConsoleLogger(bool isDebug) : ILogger
    {
        private const string PLEASE_WAIT = "Please wait ....";

        public bool IsDebug => isDebug;

        public async Task LogInfo(string msg)
        {
            await Console.Out.WriteLineAsync(msg);
        }
        public async Task LogDebug(string msg)
        {
            if (isDebug)
            {
                await Console.Out.WriteLineAsync(msg);
            }
        }

        public async Task LogError(string err, [CallerMemberName] string methodName = "")
        {
            if (isDebug)
                await Console.Error.WriteLineAsync($"{methodName}: {err}");
            else
                await Console.Error.WriteLineAsync($"{err}");
        }

        public async Task ShowProgress()
        {
            await Console.Out.WriteLineAsync(PLEASE_WAIT);
        }
    }
}
