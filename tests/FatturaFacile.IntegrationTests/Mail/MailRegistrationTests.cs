// <copyright file="MailRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Infrastructure.Associations;
using FatturaFacile.Infrastructure.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Mail;

public sealed class MailRegistrationTests
{
    [Fact]
    public void WithoutAHost_TheStandInMailerIsUsed()
    {
        using var provider = Build([]);
        using var scope = provider.CreateScope();

        _ = Assert.IsType<LoggingAssociationMailer>(scope.ServiceProvider.GetRequiredService<IAssociationMailer>());
    }

    [Fact]
    public void WithAHost_TheSendingMailerIsUsedAndTheLinksFallBackToTheApplicationAddress()
    {
        using var provider = Build(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Mail:Host"] = "smtp.example.test",
            ["Mail:FromAddress"] = "from@example.test",
            ["App:FrontendUrl"] = "https://app.example.test",
        });
        using var scope = provider.CreateScope();

        _ = Assert.IsType<SmtpAssociationMailer>(scope.ServiceProvider.GetRequiredService<IAssociationMailer>());
        Assert.Equal("https://app.example.test", scope.ServiceProvider.GetRequiredService<IOptions<MailOptions>>().Value.FrontendUrl);
    }

    [Fact]
    public void AHostWithoutASender_IsRefused()
    {
        using var provider = Build(new Dictionary<string, string?>(StringComparer.Ordinal) { ["Mail:Host"] = "smtp.example.test" });

        _ = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IOptions<MailOptions>>().Value);
    }

    private static ServiceProvider Build(Dictionary<string, string?> settings)
    {
        var services = new ServiceCollection();
        _ = services.AddLogging();
        _ = services.AddMailTransport(new ConfigurationBuilder().AddInMemoryCollection(settings).Build());
        services.TryAddMailer<IAssociationMailer, SmtpAssociationMailer, LoggingAssociationMailer>();
        return services.BuildServiceProvider();
    }
}
