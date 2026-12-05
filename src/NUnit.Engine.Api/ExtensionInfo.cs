// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Collections.Generic;
using System.Runtime.Versioning;

namespace NUnit.Engine
{
    /// <summary>
    /// Information about an installed extension, as reported to runners
    /// by <see cref="IExtensionService"/>. It is a snapshot taken when the
    /// information was requested, not a live view of the extension.
    /// </summary>
    public sealed class ExtensionInfo
    {
        private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> NoProperties =
            new Dictionary<string, IReadOnlyList<string>>();

        /// <summary>
        /// Gets the full name of the extension type.
        /// </summary>
        public string TypeName { get; init; } = string.Empty;

        /// <summary>
        /// Gets the path of the extension point the extension is attached to.
        /// </summary>
        public string Path { get; init; } = string.Empty;

        /// <summary>
        /// Gets the description of the extension, if it has one.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Gets a value indicating whether the extension is enabled.
        /// </summary>
        public bool Enabled { get; init; }

        /// <summary>
        /// Gets the status of the extension.
        /// </summary>
        public ExtensionInfoStatus Status { get; init; }

        /// <summary>
        /// Gets a description of the error that occurred loading the extension,
        /// or null if there was none.
        /// </summary>
        public string? Error { get; init; }

        /// <summary>
        /// Gets the path of the assembly containing the extension.
        /// </summary>
        public string AssemblyPath { get; init; } = string.Empty;

        /// <summary>
        /// Gets the version of the assembly containing the extension, if known.
        /// </summary>
        public Version? AssemblyVersion { get; init; }

        /// <summary>
        /// Gets the target framework of the assembly containing the extension, if known.
        /// </summary>
        public FrameworkName? AssemblyTargetFramework { get; init; }

        /// <summary>
        /// Gets the properties of the extension. Each property name maps to
        /// one or more values.
        /// </summary>
        public IReadOnlyDictionary<string, IReadOnlyList<string>> Properties { get; init; } = NoProperties;
    }
}
