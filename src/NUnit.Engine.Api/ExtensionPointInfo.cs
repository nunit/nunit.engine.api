// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Collections.Generic;

namespace NUnit.Engine
{
    /// <summary>
    /// Information about an extension point and the extensions attached to it,
    /// as reported to runners by <see cref="IExtensionService"/>. It is a snapshot
    /// taken when the information was requested, not a live view.
    /// </summary>
    public sealed class ExtensionPointInfo
    {
        /// <summary>
        /// Gets the unique path identifying the extension point.
        /// </summary>
        public string Path { get; init; } = string.Empty;

        /// <summary>
        /// Gets the description of the extension point, if it has one.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Gets the full name of the type that extensions of this point must implement.
        /// </summary>
        public string TypeName { get; init; } = string.Empty;

        /// <summary>
        /// Gets the extensions attached to this extension point.
        /// </summary>
        public IReadOnlyList<ExtensionInfo> Extensions { get; init; } = Array.Empty<ExtensionInfo>();
    }
}
