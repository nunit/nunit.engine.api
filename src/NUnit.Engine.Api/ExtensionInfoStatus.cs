// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

namespace NUnit.Engine
{
    /// <summary>
    /// The status of an extension, as reported to runners in an <see cref="ExtensionInfo"/>.
    /// </summary>
    public enum ExtensionInfoStatus
    {
        /// <summary>
        /// The extension has not yet been loaded.
        /// </summary>
        Unloaded,

        /// <summary>
        /// The extension has been loaded.
        /// </summary>
        Loaded,

        /// <summary>
        /// An error occurred trying to load the extension. See <see cref="ExtensionInfo.Error"/>.
        /// </summary>
        Error,

        /// <summary>
        /// The extension doesn't match any known extension point.
        /// </summary>
        Unknown,
    }
}
