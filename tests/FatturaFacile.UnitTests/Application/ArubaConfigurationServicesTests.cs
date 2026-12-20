// <copyright file="ArubaConfigurationServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The vault of the secrets, the store and the validators of the Aruba configuration and of the uploads.</summary>
public sealed class ArubaConfigurationServicesTests
{
    private readonly Mock<ISecretProtector> _protector = new();
    private readonly Mock<IRepository<ArubaConfiguration>> _configurations = new();

    /// <summary>Initializes a new instance of the <see cref="ArubaConfigurationServicesTests"/> class.</summary>
    public ArubaConfigurationServicesTests()
    {
        _protector.Setup(p => p.Protect(It.IsAny<string>())).Returns<string>(value => "protected:" + value);
        _protector.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(value => value["protected:".Length..]);
    }

    /// <summary>Values are protected and revealed, nothing is protected for an empty value, and the fingerprint is stable.</summary>
    [Fact]
    public void Vault_ProtectsAndRevealsValues()
    {
        var vault = new ArubaCredentialVault(_protector.Object);

        Assert.Equal("protected:abc", vault.Protect("abc"));
        Assert.Null(vault.Protect(null));
        Assert.Null(vault.Protect(string.Empty));
        Assert.Equal("abc", vault.Reveal("protected:abc"));
        Assert.Null(vault.Reveal(null));
        Assert.Null(vault.Reveal(string.Empty));
        Assert.Equal(ArubaCredentialVault.Hash("secret"), ArubaCredentialVault.Hash("secret"));
        Assert.NotEqual(ArubaCredentialVault.Hash("secret"), ArubaCredentialVault.Hash("other"));
        Assert.Equal(64, ArubaCredentialVault.Hash("secret").Length);
        Assert.Throws<ArgumentNullException>(() => ArubaCredentialVault.Hash(null!));
    }

    /// <summary>The credentials to present to Aruba are revealed, and a rotated secret is stored protected with its fingerprint.</summary>
    [Fact]
    public void Vault_BuildsTheAccountAndRotatesTheSecret()
    {
        var vault = new ArubaCredentialVault(_protector.Object);
        var configuration = new ArubaConfiguration
        {
            Environment = "production",
            Username = "protected:user",
            Password = "protected:pw",
            SenderCountryCode = "IT",
            SenderVatCode = "01234567890",
        };

        var account = vault.AccountOf(configuration);
        var secret = vault.RotateWebhookSecret(configuration);

        Assert.Equal(new ArubaAccount("production", "user", "pw", "IT", "01234567890"), account);
        Assert.Equal(40, secret.Length);
        Assert.Equal("protected:" + secret, configuration.WebhookSecret);
        Assert.Equal(ArubaCredentialVault.Hash(secret), configuration.WebhookSecretHash);
        Assert.NotEqual(secret, vault.RotateWebhookSecret(configuration));
        Assert.Throws<ArgumentNullException>(() => vault.AccountOf(null!));
        Assert.Throws<ArgumentNullException>(() => vault.RotateWebhookSecret(null!));
    }

    /// <summary>The store finds the only configuration, requires it when asked, and refuses a connection that is switched off.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_FindsAndRequiresTheConfiguration()
    {
        var store = new ArubaConfigurationStore(_configurations.Object);
        _configurations.Setup(c => c.ListAsync(It.IsAny<Expression<Func<ArubaConfiguration, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);

        Assert.Null(await store.FindAsync(CancellationToken.None));
        Assert.Null(await store.FindEnabledAsync(CancellationToken.None));
        await Assert.ThrowsAsync<FatturaFacile.Domain.Exceptions.BusinessRuleViolationException>(() => store.RequireAsync(CancellationToken.None));

        var on = new ArubaConfiguration();
        _configurations.Setup(c => c.ListAsync(It.IsAny<Expression<Func<ArubaConfiguration, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([on]);
        Assert.Same(on, await store.RequireAsync(CancellationToken.None));
        Assert.Same(on, await store.FindEnabledAsync(CancellationToken.None));

        _configurations.Setup(c => c.ListAsync(It.IsAny<Expression<Func<ArubaConfiguration, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([new ArubaConfiguration { Enabled = false }]);
        await Assert.ThrowsAsync<FatturaFacile.Domain.Exceptions.BusinessRuleViolationException>(() => store.FindEnabledAsync(CancellationToken.None));
    }

    /// <summary>The plans are indexed by tier and the defaults of a configuration are the first plan.</summary>
    [Fact]
    public void Tiers_StartWithTheDefaultPlan()
    {
        var configuration = new ArubaConfiguration();

        Assert.Equal(3, ArubaTier.All.Count);
        Assert.Equal(ArubaTier.All[0].HourlyLimit, configuration.HourlyLimit);
        Assert.Equal(ArubaTier.All[0].AnnualLimit, configuration.AnnualLimit);
        Assert.Equal(ArubaConfiguration.DefaultCodiceDestinatario, configuration.CodiceDestinatario);
        Assert.Equal(new[] { "signed", "unsigned" }, ArubaUploadKinds.All);
        Assert.Equal(new[] { "demo", "production" }, ArubaEnvironments.All);
        Assert.True(ArubaWebhookEndpoints.IsKnown("updateUsage"));
        Assert.False(ArubaWebhookEndpoints.IsKnown("UPDATEUSAGE"));
        Assert.False(ArubaWebhookEndpoints.IsKnown(null));
    }

    /// <summary>The update validator accepts a complete command and reports each wrong field.</summary>
    [Fact]
    public void UpdateValidator_ChecksEveryField()
    {
        var validator = new UpdateArubaConfigurationCommandValidator();
        var valid = new UpdateArubaConfigurationCommand("demo", "u", "p", "ABC1234", SenderVatCode: default, "IT", AutoSign: true, Enabled: true, Tier: 2, ActivateChannel: false);
        var invalid = new UpdateArubaConfigurationCommand(
            "x",
            new string('u', 191),
            new string('p', 191),
            "abc-123",
            new FatturaFacile.Application.Messaging.Optional<string?>(new string('1', 21)),
            "I1",
            AutoSign: null,
            Enabled: null,
            Tier: 3,
            ActivateChannel: false);
        var missing = new UpdateArubaConfigurationCommand(Environment: null, Username: null, Password: null, CodiceDestinatario: null, SenderVatCode: default, SenderCountryCode: null, AutoSign: null, Enabled: null, Tier: null, ActivateChannel: false);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(
            new[] { "environment", "username", "password", "codice_destinatario", "sender_vat_code", "sender_country_code", "tier" },
            validator.Validate(invalid).Errors.Select(e => e.PropertyName));
        Assert.Equal(new[] { "environment" }, validator.Validate(missing).Errors.Select(e => e.PropertyName));
    }

    /// <summary>The upload validators require the file, limit its size and the sender VAT number.</summary>
    [Fact]
    public void UploadValidators_CheckTheFileAndTheSender()
    {
        var options = Options.Create(new ArubaEInvoicingOptions { MaxFileBytes = 2048 });
        var upload = new UploadArubaInvoiceCommandValidator(options);
        var preflight = new PreflightArubaUploadQueryValidator(options);
        ReadOnlyMemory<byte>? small = new byte[10];
        ReadOnlyMemory<byte>? large = new byte[2049];

        Assert.True(upload.Validate(new UploadArubaInvoiceCommand("signed", "a.xml", small, DryRun: false, SkipExtraSchema: false, "01234567890")).IsValid);
        Assert.Equal(new[] { "file" }, upload.Validate(new UploadArubaInvoiceCommand("signed", FileName: null, small, DryRun: false, SkipExtraSchema: false, SenderVat: null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(new[] { "file" }, upload.Validate(new UploadArubaInvoiceCommand("signed", "a.xml", Content: null, DryRun: false, SkipExtraSchema: false, SenderVat: null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("2 kilobytes", upload.Validate(new UploadArubaInvoiceCommand("signed", "a.xml", large, DryRun: false, SkipExtraSchema: false, SenderVat: null)).Errors.Single().ErrorMessage, StringComparison.Ordinal);
        Assert.Equal(new[] { "sender_vat" }, upload.Validate(new UploadArubaInvoiceCommand("signed", "a.xml", small, DryRun: false, SkipExtraSchema: false, new string('1', 21))).Errors.Select(e => e.PropertyName));
        Assert.True(preflight.Validate(new PreflightArubaUploadQuery("signed", "a.xml", small, SkipExtraSchema: false, SenderVat: null)).IsValid);
        Assert.Equal(new[] { "file", "sender_vat" }, preflight.Validate(new PreflightArubaUploadQuery("signed", FileName: null, Content: null, SkipExtraSchema: false, new string('1', 21))).Errors.Select(e => e.PropertyName));
        Assert.Throws<ArgumentNullException>(() => new UploadArubaInvoiceCommandValidator(null!));
        Assert.Throws<ArgumentNullException>(() => new PreflightArubaUploadQueryValidator(null!));
        Assert.Throws<ArgumentNullException>(() => ArubaUploadFileRules.Check<UploadArubaInvoiceCommand>(null!, "a", content: null, senderVat: null, maxBytes: 1));
    }

    /// <summary>Every handler of the module refuses a missing request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Handlers_RefuseAMissingRequest()
    {
        var token = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaConfigurationQueryHandler(null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateArubaConfigurationCommandHandler(null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new TestArubaConnectionCommandHandler(null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new RotateArubaWebhookSecretCommandHandler(null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListArubaMulticedentiQueryHandler(null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaMulticedenteQueryHandler(null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new SyncArubaMulticedentiCommandHandler(null!, null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ReportArubaMulticedentiCommandHandler(null!, null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListArubaSimulatorTypesQueryHandler().Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaSummaryQueryHandler(null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new SyncArubaCommandHandler(null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new PreflightArubaUploadQueryHandler(null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UploadArubaInvoiceCommandHandler(null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ProcessArubaWebhookCommandHandler(null!, null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ImportArubaInvoiceCommandHandler(null!, null!, null!).Handle(null!, token));
    }
}
