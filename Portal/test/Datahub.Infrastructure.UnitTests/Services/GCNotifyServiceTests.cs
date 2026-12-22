using System.Reflection;
using System.Runtime.CompilerServices;
using Datahub.Infrastructure.Services.Notification;
using Microsoft.Extensions.Logging.Abstractions;

namespace Datahub.Infrastructure.UnitTests.Services
{
    public class GCNotifyServiceTests
    {
        private readonly GCNotifyService _service = CreateService();

        private static GCNotifyService CreateService()
        {
            // The constructor downloads mappings from Azure. GetTemplateId only needs the logger and supplied JSON.
            var service = (GCNotifyService)RuntimeHelpers.GetUninitializedObject(typeof(GCNotifyService));
            typeof(GCNotifyService).GetField("_logger", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(service, NullLogger<GCNotifyService>.Instance);
            return service;
        }

        [TestCase("", "empty")]
        [TestCase("   ", "empty")]
        [TestCase("{", "Invalid")]
        public void InvalidMappingsIdentifyConfigurationFile(string json, string reason)
        {
            var error = Assert.Throws<InvalidOperationException>(() => _service.GetTemplateId("user-invited", json));
            Assert.That(error?.Message, Does.Contain("docs/gcnotify-mappings.json").And.Contain(reason));
        }

        [TestCase("{}")]
        [TestCase("{\"user-invited\":\" \"}")]
        public void MissingInvitationTemplateIdentifiesTemplate(string json)
        {
            var error = Assert.Throws<KeyNotFoundException>(() => _service.GetTemplateId("user-invited", json));
            Assert.That(error?.Message, Does.Contain("user-invited"));
        }

        [Test]
        public void ValidMappingResolvesInvitationTemplate()
        {
            var id = _service.GetTemplateId("user-invited", "{\"user-invited\":\"invite-template\"}");
            Assert.That(id, Is.EqualTo("invite-template"));
        }
    }
}
