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

namespace AlmLabMgmtClient.SDK.Util
{
    public class JUnitParser(string entityId, EntityType entityType)
    {
        private const string TESTSET_NAME = "testset-name";
        private const string TESTSET_ID = "testset-id";
        private const string TEST_SUBTYPE = "test-subtype";
        private const string TESTCYCL_ID = "testcycl-id";
        private const string TEST_CONFIG_NAME = "test-config-name";
        private const string DURATION = "duration";
        private const string START_EXEC_TIME = "start-exec-time";
        private const string START_EXEC_DATE = "start-exec-date";
        private const string PASSED = "Passed";
        private const string FAILED = "Failed";
        private const string NO_RUN = "No Run";
        private const string ZERO = "0";

        public TestSuites ToModel(IList<IDictionary<string, string>> testInstanceRuns, string entityName, string url, string domain, string project)
        {
            var testSuites = BuildTestSuitesFromInstanceRuns(testInstanceRuns, entityName, url, domain, project);

            return CreateTestSuites(testSuites);
        }

        private TestSuites CreateTestSuites(IDictionary<string, TestSuite> suitesById)
        {
            TestSuites res = new();
            List<TestSuite> testsuites = res.ListOfTestSuites;
            suitesById.Values.ForEach(testsuites.Add);
            return res;
        }

        private IDictionary<string, TestSuite> BuildTestSuitesFromInstanceRuns(IList<IDictionary<string, string>> testInstanceRuns, string entityName, string url, string domain, string project)
        {
            Dictionary<string, TestSuite> suitesById = [];
            foreach (var testInstanceRun in testInstanceRuns)
            {
                string suiteId = entityType == EntityType.BVS ? GetValue(testInstanceRun, TESTSET_ID) : entityId;
                if (suiteId.IsNullOrWhiteSpace())
                {
                    suiteId = entityId;
                }

                if (!suitesById.TryGetValue(suiteId, out TestSuite testsuite))
                {
                    testsuite = new()
                    {
                        Id = suiteId,
                        AlmLabEntityName = GetEntityName(testInstanceRun, entityName)
                    };
                    suitesById.Add(suiteId, testsuite);
                }
                testsuite.ListOfTestCases.Add(GetTestCase(testInstanceRun, entityName, url, domain, project));
            }
            return suitesById;
        }

        private TestCase GetTestCase(IDictionary<string, string> entity, string entityName, string url, string domain, string project)
        {
            string reportUrl = TestCaseStatusUpdater.GetTestInstanceRunUrl(entity, url, domain, project);
            TestCase tc = new TestCase
            {
                Classname = GetTestCaseXmlName(entity, entityName),
                Name = GetTestName(entity),
                Id = GetValue(entity, TESTCYCL_ID),
                Time = GetTime(entity),
                StartExecDateTime = GetTimestamp(entity),
                Type = entity[TEST_SUBTYPE],
                Report = reportUrl
            };
            TestCaseStatusUpdater.Update(tc, entity, url, domain, project);

            List<string> details = [];
            AddDetail(details, "Test subtype", GetValue(entity, TEST_SUBTYPE));
            AddDetail(details, "Run ID", GetValue(entity, "run-id"));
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
            private const string RUN_ID = "run-id";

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