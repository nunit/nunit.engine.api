// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Xml;

namespace NUnit.Engine
{
    /// <summary>
    /// Interface implemented by all test runners.
    /// </summary>
    /// <remarks>
    /// For each operation that needs the tests, the runner obtains what it needs to
    /// load them, such as an agent, and disposes of it when the operation ends. A run
    /// keeps them until the run ends. The XML describing the tests is kept, so it can
    /// be returned again without loading the tests. Whether the test assemblies are
    /// unloaded, and their files released, when the runner disposes of what it used
    /// depends on the agent: an agent that runs in its own process releases them when
    /// the process ends.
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
        /// What was used to load the tests is disposed of before the method returns, and
        /// only the result is kept. This method is normally optional, since Explore and
        /// Run load the tests when necessary. It is kept to make it easier to convert
        /// older programs that use it.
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
