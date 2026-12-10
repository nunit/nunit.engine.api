// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Xml;

namespace NUnit.Engine
{
    /// <summary>
    /// Interface implemented by all test runners.
    /// </summary>
    /// <remarks>
    /// The runner loads the test assemblies for each operation that needs them, and
    /// unloads them when the operation ends, so that the files are not locked between
    /// operations. A run keeps its assemblies loaded until it ends. The XML describing
    /// the loaded tests is kept, so it can be returned again without reloading.
    /// </remarks>
    public interface ITestRunner : IDisposable
    {
        /// <summary>
        /// Get a flag indicating whether a test is running
        /// </summary>
        bool IsTestRunning { get; }

        /// <summary>
        /// Load the TestPackage and return a description of the tests it contains.
        /// </summary>
        /// <returns>An XmlNode representing the loaded package.</returns>
        /// <remarks>
        /// The test assemblies are unloaded again before the method returns. Only the
        /// result is kept. This method is normally optional, since Explore and Run load
        /// the tests when necessary. It is kept to make it easier to convert older
        /// programs that use it.
        /// </remarks>
        XmlNode Load();

        /// <summary>
        /// Discard the result kept from loading or exploring the TestPackage, so that
        /// the next call to Explore loads the tests again. If there is none, the call
        /// is ignored.
        /// </summary>
        void Unload();

        /// <summary>
        /// Load the TestPackage again, replacing the result that was kept. Use it when
        /// the test assemblies or the package settings have changed.
        /// </summary>
        /// <returns>An XmlNode representing the loaded package.</returns>
        XmlNode Reload();

        /// <summary>
        /// Count the test cases that would be run under
        /// the specified filter. The tests are loaded to count them.
        /// </summary>
        /// <param name="filter">A TestFilter</param>
        /// <returns>The count of test cases</returns>
        int CountTestCases(TestFilter filter);

        /// <summary>
        /// Run the tests in the TestPackage and return a test result. The tests
        /// are run synchronously and the listener interface is notified as it progresses.
        /// </summary>
        /// <param name="listener">The listener that receives progress reports or null, to avoid transmitting those reports.</param>
        /// <param name="filter">A TestFilter used to select tests</param>
        /// <returns>An XmlNode giving the result of the test execution</returns>
        XmlNode Run(ITestEventListener? listener, TestFilter filter);

        /// <summary>
        /// Start a run of the tests in the TestPackage. The tests are run
        /// asynchronously and the listener interface is notified as it progresses.
        /// </summary>
        /// <param name="listener">The listener that receives progress reports or null, to avoid transmitting those reports.</param>
        /// <param name="filter">A TestFilter used to select tests</param>
        ITestRun RunAsync(ITestEventListener? listener, TestFilter filter);

        /// <summary>
        /// Request the ongoing test run to stop. If no  test is running,
        /// the call is ignored.
        /// </summary>
        void RequestStop();

        /// <summary>
        /// Force the test run to stop, killing any active agent processes if necessary.
        /// </summary>
        void ForcedStop();

        /// <summary>
        /// Explore the TestPackage and return information about the tests found.
        /// </summary>
        /// <remarks>
        /// If the tests were already loaded or explored, the result that was kept is
        /// returned without loading them again. Call Reload to pick up changes.
        /// </remarks>
        /// <param name="filter">The TestFilter to be used in selecting tests to explore.</param>
        /// <returns>An XmlNode representing the tests found.</returns>
        XmlNode Explore(TestFilter filter);
    }
}
