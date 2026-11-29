// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Collections.Generic;
using NUnit.Extensibility;

namespace NUnit.Engine
{
    /// <summary>
    /// The IExtensionService interface allows a runner to manage extensions.
    /// </summary>
    public interface IExtensionService
    {
        /// <summary>
        /// Gets an enumeration of all extension points in the engine.
        /// </summary>
        /// <returns>An enumeration of IExtensionPoints. </returns>
        IEnumerable<IExtensionPoint> ExtensionPoints { get; }

        /// <summary>
        /// Gets an enumeration of all installed Extensions.
        /// </summary>
        /// <returns>An enumeration of IExtensionNodes</returns>
        IEnumerable<IExtensionNode> Extensions { get; }

        /// <summary>
        /// Find candidate extension assemblies starting from a given base directory,
        /// and using the contained '.addins' files to direct the search.
        /// </summary>
        /// <param name="initialDirectory">Path to the initial directory.</param>
        /// <remarks>
        /// Obsolete: add the directory to ITestEngine.ExtensionDirectories before the
        /// engine is initialized. Once the engine has started, this method throws an
        /// InvalidOperationException. It will be removed in 5.0.
        /// </remarks>
        [Obsolete("Add the directory to ITestEngine.ExtensionDirectories before the engine is initialized. This method will be removed in 5.0.")]
        void FindExtensionAssemblies(string initialDirectory);

        /// <summary>
        /// Get an IExtensionPoint based on its unique identifying path.
        /// </summary>
        /// <returns>A single IExtensionPoint with the specified path if it exists. Otherwise null.</returns>
        IExtensionPoint? GetExtensionPoint(string path);

        /// <summary>
        /// Get an enumeration of IExtensionNodes based on their identifying path.
        /// </summary>
        /// <returns>An enumeration of IExtensionNodes.</returns>
        IEnumerable<IExtensionNode> GetExtensionNodes(string path);

        /// <summary>
        /// Enable or disable an extension
        /// </summary>
        void EnableExtension(string typeName, bool enabled);

        /// <summary>
        /// Does nothing. The engine installs all extensions when it is initialized,
        /// including those in ITestEngine.ExtensionDirectories.
        /// </summary>
        /// <remarks>
        /// Obsolete: callers can simply remove the call. It will be removed in 5.0.
        /// </remarks>
        [Obsolete("Extensions are installed when the engine is initialized. Add extra directories to ITestEngine.ExtensionDirectories beforehand, and remove this call. This method will be removed in 5.0.")]
        void InstallExtensions();

        /// <summary>
        /// Get extension objects for all nodes of a given type
        /// </summary>
        /// <returns>An enumeration of T</returns>
        IEnumerable<T> GetExtensions<T>();

        /// <summary>
        /// Get all extension nodes of a given Type.
        /// </summary>
        /// An enumeration of IExtensionNodes for Type T.
        IEnumerable<IExtensionNode> GetExtensionNodes<T>();
    }
}
