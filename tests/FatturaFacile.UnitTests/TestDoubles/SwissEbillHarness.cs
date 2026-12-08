// <copyright file="SwissEbillHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The collaborators of the Swiss eBill handlers: in-memory issuers, a scripted gateway and a reversible protector.
/// </summary>
public sealed class SwissEbillHarness
{
    public const string Prefix = "enc:";

    public SwissEbillHarness()
    {
        _ = Secrets.Setup(s => s.Protect(It.IsAny<string>())).Returns((string value) => Prefix + value);
        _ = Secrets.Setup(s => s.Unprotect(It.IsAny<string>())).Returns((string value) => value[Prefix.Length..]);
        _ = Resolver.Setup(r => r.For(It.IsAny<string>())).Returns(Gateway.Object);
        _ = Clock.Setup(c => c.UtcNow).Returns(() => Now);
    }

    public DateTime Now { get; set; } = new(2026, 3, 5, 12, 0, 0, DateTimeKind.Utc);

    public InMemoryRepository<EbillSetting> Settings { get; } = new();

    public InMemoryRepository<EbillTransmission> Transmissions { get; } = new();

    public InMemoryRepository<EbillParticipantLookup> Lookups { get; } = new();

    public Mock<ISecretProtector> Secrets { get; } = new();

    public Mock<IEbillGateway> Gateway { get; } = new();

    public Mock<IEbillGatewayResolver> Resolver { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public SwissEbillOptions Options { get; } = new();

    public EbillSettingStore Store => new(Settings);

    public ParticipantDirectory Directory =>
        new(Store, Lookups, Resolver.Object, Secrets.Object, Clock.Object, UnitOfWork.Object, Microsoft.Extensions.Options.Options.Create(Options));

    public EbillSetting AddSetting(bool isDefault = true, bool enabled = false, string provider = EbillProviders.SandboxSimulator)
    {
        var setting = new EbillSetting(Guid.NewGuid().ToString("N"));
        setting.SetDefault(isDefault);
        setting.SetChannel(provider, EbillProtocols.RestJsonXml, apiBaseUrl: null, clientId: null);
        setting.SetDelivery(enabled, autoSend: false, attachCourtesyPdf: true, EbillDocumentVersions.SixEbillXml);
        Settings.Items.Add(setting);
        return setting;
    }
}
