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

using HpToolsLauncher.Common;

namespace FTL.AlmLab.SDK.Util
{
    public class Credentials
    {
        private readonly bool _isSSO;
        private readonly string _usernameOrClientId;
        private readonly string _passwordOrSecret;
        public Credentials(bool isSSO, string usernameOrClientId, string passwordOrSecret)
        {
            if (usernameOrClientId.IsNullOrWhiteSpace())
                throw new AlmLabException("Missing username / clientId.");
            if (isSSO && passwordOrSecret.IsNullOrWhiteSpace())
                throw new AlmLabException("Missing Api Key Secret.");

            _isSSO = isSSO;
            _usernameOrClientId = usernameOrClientId;
            _passwordOrSecret = passwordOrSecret;
        }
        public bool IsSSO => _isSSO;
        public string UsernameOrClientID => _usernameOrClientId;
        public string PasswordOrSecret => _passwordOrSecret;

    }
}
