// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;

namespace NUnit.Engine.Api
{
    /// <summary>
    /// Hosts give extension directories to the engine before it is initialized,
    /// instead of adding them to the extension service and then telling it to
    /// install. These tests pin that shape of the API.
    /// </summary>
    public class ExtensionDirectoryApiTests
    {
        [Test]
        public void TestEngineHasExtensionDirectoriesList()
        {
            PropertyInfo property = typeof(ITestEngine).GetProperty("ExtensionDirectories");

            Assert.That(property, Is.Not.Null, "ITestEngine.ExtensionDirectories is missing");
            Assert.That(property.PropertyType, Is.EqualTo(typeof(IList<string>)));
            Assert.That(property.CanRead, Is.True);
            Assert.That(property.CanWrite, Is.False, "Hosts add to the list; they don't replace it");
        }

        [TestCase(nameof(IExtensionService.InstallExtensions), new Type[0])]
        [TestCase(nameof(IExtensionService.FindExtensionAssemblies), new[] { typeof(string) })]
        public void ExtensionServiceSetupMethodsAreObsolete(string name, Type[] parameters)
        {
            MethodInfo method = typeof(IExtensionService).GetMethod(name, parameters);
            Assert.That(method, Is.Not.Null, $"IExtensionService.{name} is missing");

            var obsolete = method.GetCustomAttribute<ObsoleteAttribute>();

            Assert.That(obsolete, Is.Not.Null, $"IExtensionService.{name} is not marked [Obsolete]");
            Assert.That(obsolete.IsError, Is.False, "Callers must keep compiling until 5.0");
            Assert.That(obsolete.Message, Does.Contain("ITestEngine.ExtensionDirectories"));
        }
    }
}
