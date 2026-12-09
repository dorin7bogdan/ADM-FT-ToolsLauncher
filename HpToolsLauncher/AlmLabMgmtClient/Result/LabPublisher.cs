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

using FTL.ALMLab.SDK;
using FTL.ALMLab.SDK.Interface;
using FTL.ALMLab.SDK.Request;
using FTL.ALMLab.SDK.Util;
using HpToolsLauncher.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FTL.ALMLab.Result
{
    public class LabPublisher(IClient client, string entityId, string runId, string nameSuffix, EntityType entityType) : Publisher(client, entityId, runId, nameSuffix, entityType)
    {
        private const string NAME = "name";

        protected async override Task<string> GetEntityName()
        {
            string name = "Unnamed Entity";
            try
            {
                Response response = await GetRunEntityName();
                if (response.IsOK && !response.Data.IsNullOrWhiteSpace())
                {
                    name = Xml.GetAttributeValue(response.Data, NAME);
                }
                else
                {
                    await _logger.LogError($"Failed to get Entity name. Exception: {response.Error}");
                }
            }
            catch (ThreadInterruptedException)
            {
                throw;
            }
            catch (Exception e)
            {
                await _logger.LogError(e.Message);
            }

            return name;
        }

        protected override GetRequestBase GetRunEntityTestSetRunsRequest(IClient client, string runId)
        {
            return new GetLabRunEntityTestSetRunsRequest(_client, _runId, _entityType);
        }
    }
}