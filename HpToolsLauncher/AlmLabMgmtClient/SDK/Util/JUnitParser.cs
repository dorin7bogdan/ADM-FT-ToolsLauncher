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

using FTL.ALMLab.Result.Model;
using FTL.ALMLab.SDK.Util;
using HpToolsLauncher.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AlmLabMgmtClient.SDK.Util
{
    public class JUnitParser(string entityId, EntityType entityType)
    {
        private const string TESTSET_NAME = "testset-name";
        private const string TESTSET_ID = "testset-id";
        private const string TEST_SUBTYPE = "test-subtype";
        private const string TESTCYCL_ID = "testcycl-id";
        private const string TEST_CONFIG_NAME = "test-config-name";
        private const string RUN_ID = "run-id";
        private const string DURATION = "duration";
        private const string START_EXEC_TIME = "start-exec-time";
        private const string START_EXEC_DATE = "start-exec-date";
        private const string PASSED = "Passed";
        private const string FAILED = "Failed";
        private const string NO_RUN = "No Run";
        private const string ZERO = "0";

        public TestSuites ToModel(IList<IDictionary<string, string>> testInstanceRuns, string entityName, string url, string domain, string project)
        {
            TestSuites res = new();
            BuildTestSuitesFromInstanceRuns(testInstanceRuns, res.ListOfTestSuites, entityName, url, domain, project);
            return res;
        }

        private void BuildTestSuitesFromInstanceRuns(IList<IDictionary<string, string>> testInstanceRuns, List<TestSuite> testSuites, string entityName, string url, string domain, string project)
        {
            if (testInstanceRuns.IsNullOrEmpty())
            {
                return;
            }

            Dictionary<string, TestSuite> suitesById = [];
            foreach (var testInstanceRun in testInstanceRuns.OrderBy(GetRunIdSortKey))
            {
                string suiteId = GetSuiteId(testInstanceRun);
                if (!suitesById.TryGetValue(suiteId, out TestSuite testsuite))
                {
                    testsuite = new()
                    {
                        Id = suiteId,
                        AlmLabEntityName = GetEntityName(testInstanceRun, entityName)
                    };
                    suitesById.Add(suiteId, testsuite);
                    testSuites.Add(testsuite);
                }
                testsuite.ListOfTestCases.Add(GetTestCase(testInstanceRun, entityName, url, domain, project));
            }
        }

        private string GetSuiteId(IDictionary<string, string> run)
        {
            if (entityType == EntityType.BVS)
            {
                string testSetId = GetValue(run, TESTSET_ID);
                if (!testSetId.IsNullOrWhiteSpace())
                {
                    return testSetId;
                }
            }
            return entityId;
        }

        private static long GetRunIdSortKey(IDictionary<string, string> run) =>
            long.TryParse(GetValue(run, RUN_ID), NumberStyles.Integer, CultureInfo.InvariantCulture, out long runId) ? runId : long.MaxValue;

        private TestCase GetTestCase(IDictionary<string, string> entity, string entityName, string url, string domain, string project)
        {
            string reportUrl = TestCaseStatusUpdater.GetTestInstanceRunUrl(entity, url, domain, project);
            string runId = GetValue(entity, RUN_ID);
            string subtype = GetValue(entity, TEST_SUBTYPE);
            TestCase tc = new()
            {
                Classname = GetTestCaseXmlName(entity, entityName),
                Name = GetTestName(entity),
                Id = GetValue(entity, TESTCYCL_ID),
                RunId = runId,
                Time = GetTime(entity),
                StartExecDateTime = GetTimestamp(entity),
                Type = subtype,
                Report = reportUrl
            };
            TestCaseStatusUpdater.Update(tc, entity, url, domain, project);

            List<string> details = [];
            AddDetail(details, "Test subtype", subtype);
            AddDetail(details, "ALM test run", reportUrl);
            if (details.Count > 0)
            {
                tc.ListOfSystemOuts.Add(string.Join(Environment.NewLine, details));
            }

            return tc;
        }

        private static string GetValue(IDictionary<string, string> entity, string key)
        {
            return entity.TryGetValue(key, out string value) ? value : null;
        }

        private static void AddDetail(List<string> details, string name, string value)
        {
            if (!value.IsNullOrWhiteSpace())
            {
                details.Add($"{name}: {value}");
            }
        }

        private static string GetEntityName(IDictionary<string, string> entity, string entityName)
        {
            string name = GetValue(entity, TESTSET_NAME);
            if (name.IsNullOrWhiteSpace())
                name = entityName.IsNullOrWhiteSpace() ? "Unnamed entity" : entityName;

            return name;
        }

        private string GetTestCaseXmlName(IDictionary<string, string> entity, string entityName)
        {
            string testSetName = GetValue(entity, TESTSET_NAME);
            return testSetName.IsNullOrWhiteSpace()
                ? $"{entityName}.(Unnamed test set)"
                : $"{entityName} (id:{entityId}).{testSetName}";
        }

        private string GetTestName(IDictionary<string, string> entity)
        {
            entity.TryGetValue(TEST_CONFIG_NAME, out string testName);
            if (testName.IsNullOrWhiteSpace())
            {
                testName = "Unnamed test";
            }

            return testName;
        }

        private string GetTime(IDictionary<string, string> entity)
        {
            entity.TryGetValue(DURATION, out string time);
            if (time.IsNullOrWhiteSpace())
            {
                time = ZERO;
            }

            return time;
        }

        private string GetTimestamp(IDictionary<string, string> entity)
        {
            entity.TryGetValue(START_EXEC_DATE, out string date);
            entity.TryGetValue(START_EXEC_TIME, out string time);

            if (date.IsNullOrWhiteSpace())
                return time ?? string.Empty;
            if (time.IsNullOrWhiteSpace())
                return date;

            return $"{date} {time}";
        }

        private static class TestCaseStatusUpdater
        {
            private const string STATUS = "status";
            public static void Update(TestCase testcase, IDictionary<string, string> entity, string url, string domain, string project)
            {
                entity.TryGetValue(STATUS, out string status);
                testcase.Status = GetAzureStatus(status);
                if (testcase.Status == JUnitTestCaseStatus.ERROR)
                {
                    testcase.ListOfErrors.Add(new Error { Message = $"{status}. {GetTestInstanceRunLink(entity, url, domain, project)}" });
                }
                else if (testcase.Status == JUnitTestCaseStatus.FAIL)
                {
                    testcase.ListOfFailures.Add(new Failure { Message = $"{status}. {GetTestInstanceRunLink(entity, url, domain, project)}" });
                }
            }

            public static string GetTestInstanceRunUrl(IDictionary<string, string> entity, string url, string domain, string project)
            {
                string res = string.Empty;
                entity.TryGetValue(RUN_ID, out string runId);
                if (!runId.IsNullOrWhiteSpace())
                {
                    try
                    {
                        res = $"td://{project}.{domain}.{new Uri(url).Host}:8080/qcbin/[TestRuns]?EntityLogicalName=run&EntityID={runId}";
                    }
                    catch (UriFormatException ex)
                    {
                        throw new AlmLabException($"{url}: {ex.Message}");
                    }
                }

                return res;
            }

            private static string GetTestInstanceRunLink(IDictionary<string, string> entity, string url, string domain, string project)
            {
                string runUrl = GetTestInstanceRunUrl(entity, url, domain, project);
                return runUrl.IsNullOrWhiteSpace() ? string.Empty : $"To see the test instance run in ALM, go to: {runUrl}";
            }

            private static string GetAzureStatus(string status)
            {
                return status switch
                {
                    PASSED => JUnitTestCaseStatus.PASS,
                    NO_RUN => JUnitTestCaseStatus.ERROR,
                    FAILED => JUnitTestCaseStatus.FAIL,
                    _ => status,
                };
            }
        }
    }
}