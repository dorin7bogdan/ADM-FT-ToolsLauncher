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
using FTL.AlmLab.SDK.Request;
using FTL.AlmLab.SDK.Util;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FTL.AlmLab.SDK.Handler
{
    public class EventLogHandler(IClient client, string timeslotId) : HandlerBase(client, timeslotId)
    {
        private const string CREATION_TIME = "creation-time";
        private const string DESCRIPTION = "description";
        private const string ID = "id";

        private int _lastRead = -1;

        public async Task<bool> Log(bool logRequestUrl)
        {
            bool ok = false;
            Response eventLog = null;
            try
            {
                eventLog = await GetEventLog(logRequestUrl);
                string xml = eventLog.ToString();
                var entities = Xml.ToEntities(xml);
                foreach (var currEntity in entities)
                {
                    if (IsNew(currEntity))
                    {
                        await _logger.LogInfo($"{currEntity[CREATION_TIME]}:{currEntity[DESCRIPTION]}");
                    }
                }
                ok = true;
            }
            catch (ThreadInterruptedException)
            {
                throw;
            }
            catch (Exception ex)
            {
                await _logger.LogError($"Failed to print Event Log: {eventLog} (run id: {_runId}, reservation id: {_entityId}). Cause: {ex.Message}");

            }

            return ok;
        }

        private bool IsNew(IDictionary<string, string> currEntity)
        {
            bool isNew = false;
            if (currEntity?.ContainsKey(ID) != true)
                throw new AlmLabException("Current entity is null or does not contain the [id] key");
            if (!int.TryParse(currEntity[ID], out int currEvent))
                throw new AlmLabException($"Current entity has an invalid [id]: {currEntity[ID]}");

            if (currEvent > _lastRead)
            {
                _lastRead = currEvent;
                isNew = true;
            }

            return isNew;
        }

        private async Task<Response> GetEventLog(bool logRequestUrl)
        {
            return await new EventLogRequest(_client, _entityId).Execute(logRequestUrl);
        }
    }
}