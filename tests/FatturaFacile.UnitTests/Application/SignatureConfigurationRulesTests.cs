// <copyright file="SignatureConfigurationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Linq.Expressions;
using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the provider configurations, the templates and the policy of the electronic signature module.</summary>
public sealed class SignatureConfigurationRulesTests
{
    /// <summary>A configuration serves the framework of its territory; a dual framework needs a configuration for both.</summary>
    [Fact]
    public void ProviderJurisdictions_CoverTheFrameworks()
    {
        Assert.True(SignatureProviderJurisdictions.Covers("BOTH", SignatureJurisdictions.Eidas));
        Assert.True(SignatureProviderJurisdictions.Covers("BOTH", SignatureJurisdictions.Dual));
        Assert.True(SignatureProviderJurisdictions.Covers("EU", SignatureJurisdictions.Eidas));
        Assert.False(SignatureProviderJurisdictions.Covers("EU", SignatureJurisdictions.Zertes));
        Assert.False(SignatureProviderJurisdictions.Covers("EU", SignatureJurisdictions.Dual));
        Assert.True(SignatureProviderJurisdictions.Covers("CH", SignatureJurisdictions.Zertes));
        Assert.False(SignatureProviderJurisdictions.Covers("CH", SignatureJurisdictions.Eidas));
        Assert.False(SignatureProviderJurisdictions.Covers("XX", SignatureJurisdictions.Eidas));
        Assert.Equal(3, SignatureProviderJurisdictions.All.Count);
        Assert.Equal(7, SignatureProviders.All.Count);
        Assert.Equal("native", Assert.Single(SignatureProviders.Operational));
    }

    /// <summary>Only the built-in engine has an adapter; every provider has a capability row.</summary>
    [Fact]
    public void Catalog_OnlyTheBuiltInEngineIsAvailable()
    {
        Assert.Equal(SignatureProviders.All.Count, SignatureProviderCatalog.All.Count);
        Assert.All(SignatureProviders.All, provider => Assert.Contains(SignatureProviderCatalog.All, row => string.Equals(row.Provider, provider, StringComparison.Ordinal)));
        Assert.Single(SignatureProviderCatalog.All, row => row.Available);
        Assert.True(SignatureProviderCatalog.IsAvailable("native"));
        Assert.False(SignatureProviderCatalog.IsAvailable("swisscom"));
        Assert.DoesNotContain("FEQ", SignatureProviderCatalog.All.Single(row => row.Available).Levels);
    }

    /// <summary>The stronger of two tiers wins and a missing tier changes nothing.</summary>
    [Fact]
    public void Stronger_PicksTheHigherTier()
    {
        Assert.Equal("FEA", SignaturePolicyResolver.Stronger("FES", "FEA"));
        Assert.Equal("FEA", SignaturePolicyResolver.Stronger("FEA", "FES"));
        Assert.Equal("FEQ", SignaturePolicyResolver.Stronger("FEQ", null));
    }

    /// <summary>The template that applies from the highest amount reached wins, an inactive or other template is ignored and the floor is never relaxed.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task PolicyResolver_ChoosesTheTemplateAndKeepsTheFloor()
    {
        var wide = Template("Wide", "purchase_order", "FEA", minAmount: null);
        var large = Template("Large", "purchase_order", "FEA", minAmount: 1000m);
        var huge = Template("Huge", "purchase_order", "FEA", minAmount: 9000m);
        var weak = Template("Weak", "employment_contract", "FES", minAmount: null);
        var off = Template("Off", "quote", "FEA", minAmount: null, active: false);
        var resolver = new SignaturePolicyResolver(Templates(wide, large, huge, weak, off));

        var small = await resolver.ResolveAsync("purchase_order", 100m, CancellationToken.None);
        var middle = await resolver.ResolveAsync("purchase_order", 2000m, CancellationToken.None);
        var top = await resolver.ResolveAsync("purchase_order", 9000m, CancellationToken.None);
        var unknownAmount = await resolver.ResolveAsync("purchase_order", null, CancellationToken.None);
        var contract = await resolver.ResolveAsync("employment_contract", null, CancellationToken.None);
        var quote = await resolver.ResolveAsync("quote", null, CancellationToken.None);

        Assert.Same(wide, small.Template);
        Assert.Equal("FEA", small.MinimumLevel);
        Assert.Same(large, middle.Template);
        Assert.Same(huge, top.Template);
        Assert.Same(wide, unknownAmount.Template);
        Assert.Same(weak, contract.Template);
        Assert.Equal("FEQ", contract.MinimumLevel);
        Assert.Null(quote.Template);
        Assert.Equal("FES", quote.MinimumLevel);
        await Assert.ThrowsAsync<ArgumentNullException>(() => resolver.ResolveAsync(null!, null, CancellationToken.None));
    }

    /// <summary>A template of an envelope has to exist, be active and be for the same kind of document.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task PolicyResolver_RequiresAUsableTemplate()
    {
        var good = Template("Good", "quote", "FES", minAmount: null);
        var off = Template("Off", "quote", "FES", minAmount: null, active: false);
        var resolver = new SignaturePolicyResolver(Templates(good, off));

        Assert.Same(good, await resolver.RequireAsync(good.Id, "quote", CancellationToken.None));
        Assert.Equal("signature_template_not_found", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.RequireAsync(Guid.NewGuid(), "quote", CancellationToken.None))).Code);
        Assert.Equal("signature_template_inactive", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.RequireAsync(off.Id, "quote", CancellationToken.None))).Code);
        Assert.Equal("signature_template_type_mismatch", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.RequireAsync(good.Id, "upload", CancellationToken.None))).Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => resolver.RequireAsync(good.Id, null!, CancellationToken.None));
    }

    /// <summary>The provider of an envelope is the one asked for or the default; every refusal has its own code.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task ProviderResolver_ChoosesAUsableConfiguration()
    {
        var both = Config("Both", "native", "BOTH", isDefault: true);
        var swiss = Config("Swiss", "native", "CH");
        var off = Config("Off", "native", "BOTH", active: false);
        var remote = Config("Remote", "swisscom", "BOTH");
        var resolver = new SignatureProviderResolver(Configs(both, swiss, off, remote));

        Assert.Same(both, await resolver.ResolveAsync(null, "ZertES", CancellationToken.None));
        Assert.Same(swiss, await resolver.ResolveAsync(swiss.Id, "ZertES", CancellationToken.None));
        Assert.Equal("signature_provider_not_found", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.ResolveAsync(Guid.NewGuid(), "eIDAS", CancellationToken.None))).Code);
        Assert.Equal("signature_provider_inactive", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.ResolveAsync(off.Id, "eIDAS", CancellationToken.None))).Code);
        Assert.Equal("signature_provider_not_supported", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.ResolveAsync(remote.Id, "eIDAS", CancellationToken.None))).Code);
        Assert.Equal("signature_provider_jurisdiction_mismatch", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => resolver.ResolveAsync(swiss.Id, "eIDAS", CancellationToken.None))).Code);
        Assert.Null(await new SignatureProviderResolver(Configs(swiss, remote)).ResolveAsync(null, "eIDAS", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => resolver.ResolveAsync(null, null!, CancellationToken.None));
    }

    /// <summary>The vault seals the credentials, lists the names that are set without the password of the certificate and survives garbage.</summary>
    [Fact]
    public void CredentialVault_SealsAndOpensTheCredentials()
    {
        var vault = new SignatureCredentialVault(Protector());
        var credentials = new Dictionary<string, string>(StringComparer.Ordinal) { ["api_key"] = "secret", ["blank"] = string.Empty, [SignatureCredentialVault.CertificatePasswordField] = "pw", ["a_id"] = "1" };

        var sealedText = vault.Seal(credentials);

        Assert.NotNull(sealedText);
        Assert.Equal(["a_id", "api_key"], SignatureCredentialVault.ConfiguredNames(vault.Open(sealedText)));
        Assert.Equal("secret", vault.Open(sealedText)["api_key"]);
        Assert.Null(vault.Seal(new Dictionary<string, string>(StringComparer.Ordinal)));
        Assert.Empty(vault.Open(null));
        Assert.Empty(vault.Open("  "));
        Assert.Empty(vault.Open("p:not json"));
        Assert.Empty(vault.Open("p:null"));
        Assert.Empty(new SignatureCredentialVault(Throwing()).Open("p:{}"));
        Assert.Throws<ArgumentNullException>(() => vault.Seal(null!));
        Assert.Throws<ArgumentNullException>(() => SignatureCredentialVault.ConfiguredNames(null!));
    }

    /// <summary>The settings of a provider survive the JSON round trip.</summary>
    [Fact]
    public void Json_RoundTripsTheSettings()
    {
        var json = SignatureJson.Write(new SignatureProviderSettingsDto { BaseUrl = "https://sign.example.test", Endpoints = new Dictionary<string, string>(StringComparer.Ordinal) { ["sign"] = "/v1/sign" } });

        var settings = SignatureJson.ReadSettings(json)!;

        Assert.Equal("https://sign.example.test", settings.BaseUrl);
        Assert.Equal("/v1/sign", settings.Endpoints!["sign"]);
        Assert.Null(SignatureJson.ReadSettings(null));
        Assert.Null(SignatureJson.ReadSettings("{ nope"));
    }

    /// <summary>The mapping profile is valid and maps the configurations and the templates.</summary>
    [Fact]
    public void MappingProfile_MapsTheConfigurationAndTheTemplate()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<SignatureMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();
        var config = Config("Main", "native", "EU");
        config.CertificatePath = "signatures/x/certificate.p12";
        config.SettingsJson = SignatureJson.Write(new SignatureProviderSettingsDto { BaseUrl = "https://sign.example.test" });
        var template = Template("T", "quote", "FEA", minAmount: 10m);
        template.ReminderDaysJson = "[3,1]";

        var dto = mapper.Map<SignatureProviderConfigDto>(config);
        var plain = mapper.Map<SignatureProviderConfigDto>(Config("Plain", "native", "EU"));
        var mapped = mapper.Map<SignatureTemplateDto>(template);

        Assert.True(dto.HasCertificate);
        Assert.False(plain.HasCertificate);
        Assert.Equal("https://sign.example.test", dto.Settings!.BaseUrl);
        Assert.Null(plain.Settings);
        Assert.Empty(dto.ConfiguredCredentials);
        Assert.Equal([3, 1], mapped.ReminderDays);
        Assert.Equal(10m, mapped.MinAmount);
        Assert.Empty(mapper.Map<SignatureTemplateDto>(Template("N", "quote", "FES", minAmount: null)).ReminderDays);
    }

    /// <summary>The presenter shows the names of the credentials that are set and puts the default first.</summary>
    [Fact]
    public void Presenter_ShowsTheNamesOfTheCredentials_AndSortsTheDefaultFirst()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<SignatureMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var vault = new SignatureCredentialVault(Protector());
        var presenter = new SignatureProviderPresenter(mapper, vault);
        var first = Config("Zeta", "native", "BOTH", isDefault: true);
        first.CredentialsProtected = vault.Seal(new Dictionary<string, string>(StringComparer.Ordinal) { ["token"] = "t" });
        var second = Config("Alpha", "native", "BOTH");

        var rows = presenter.MapAll([second, first]);

        Assert.Equal(["Zeta", "Alpha"], rows.Select(r => r.Name));
        Assert.Equal(["token"], rows[0].ConfiguredCredentials);
        Assert.Throws<ArgumentNullException>(() => presenter.Map(null!));
        Assert.Throws<ArgumentNullException>(() => presenter.MapAll(null!));
    }

    /// <summary>The validator of a provider configuration refuses what the spec refuses.</summary>
    [Fact]
    public void ProviderValidator_RefusesBadInput()
    {
        var validator = new SaveSignatureProviderCommandValidator();
        var valid = Provider();
        var bad = Provider() with
        {
            Provider = "carrier",
            Jurisdiction = "MARS",
            Name = new string('n', 161),
            Credentials = new Dictionary<string, string?>(StringComparer.Ordinal) { ["token"] = new string('c', 8001) },
            BaseUrl = "http://insecure.test",
            Endpoints = new Dictionary<string, string?>(StringComparer.Ordinal) { ["sign"] = new string('e', 201) },
            IsSandbox = null,
            IsActive = null,
            IsDefault = null,
            Certificate = new SignatureUpload("cert.pem", new byte[(512 * 1024) + 1]),
            CertificatePassword = null,
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Id = Guid.NewGuid(), Provider = null }).IsValid);
        var keys = validator.Validate(bad).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var key in new[] { "provider", "jurisdiction", "name", "credentials.token", "settings.base_url", "settings.endpoints.sign", "is_sandbox", "is_active", "is_default", "certificate", "certificate_password" })
        {
            Assert.Contains(key, keys);
        }

        var missing = validator.Validate(Provider() with { Provider = null, Jurisdiction = null, Name = " " }).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("provider", missing);
        Assert.Contains("jurisdiction", missing);
        Assert.Contains("name", missing);
        Assert.Contains("settings.base_url", validator.Validate(Provider() with { BaseUrl = new string('u', 301) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("settings.base_url", validator.Validate(Provider() with { BaseUrl = "not a url" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("certificate_password", validator.Validate(Provider() with { CertificatePassword = new string('p', 201) }).Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(Provider() with { Certificate = new SignatureUpload("cert.PFX", new byte[10]), CertificatePassword = "pw" }).IsValid);
    }

    /// <summary>The validator of a template refuses what the spec refuses.</summary>
    [Fact]
    public void TemplateValidator_RefusesBadInput()
    {
        var validator = new SaveSignatureTemplateCommandValidator();
        var valid = Save();
        var bad = Save() with
        {
            Name = string.Empty,
            DocumentType = "memo",
            RequiredLevel = "FEX",
            Jurisdiction = "mars",
            RoutingMode = "diagonal",
            ExpirationDays = 91,
            ReminderDays = [1, 2, 3, 4, 5, 99],
            MinAmount = -1m,
            AmountCurrency = "USD",
            IsActive = null,
        };

        Assert.True(validator.Validate(valid).IsValid);
        var keys = validator.Validate(bad).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var key in new[] { "name", "document_type", "required_level", "jurisdiction", "routing_mode", "expiration_days", "reminder_days", "reminder_days.5", "min_amount", "amount_currency", "is_active" })
        {
            Assert.Contains(key, keys);
        }

        var empty = validator.Validate(new SaveSignatureTemplateCommand(null, null, null, null, null, null, null, null, null, null, null, null)).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("expiration_days", empty);
        Assert.Contains("name", empty);
        Assert.Contains("amount_currency", validator.Validate(Save() with { AmountCurrency = "EURO" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("name", validator.Validate(Save() with { Name = new string('n', 161) }).Errors.Select(e => e.PropertyName));
        Assert.Contains("min_amount", validator.Validate(Save() with { MinAmount = 1_000_000_000_000m }).Errors.Select(e => e.PropertyName));
        Assert.Contains("expiration_days", validator.Validate(Save() with { ExpirationDays = 0 }).Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(Save() with { AmountCurrency = "CHF", MinAmount = 0m, ReminderDays = [] }).IsValid);
    }

    /// <summary>The validators of the void, policy and preview routes refuse what the spec refuses.</summary>
    [Fact]
    public void SmallValidators_RefuseBadInput()
    {
        var voiding = new VoidSignatureEnvelopeCommandValidator();
        Assert.True(voiding.Validate(new VoidSignatureEnvelopeCommand(Guid.NewGuid(), null, null, null)).IsValid);
        Assert.Contains("reason", voiding.Validate(new VoidSignatureEnvelopeCommand(Guid.NewGuid(), new string('r', 501), null, null)).Errors.Select(e => e.PropertyName));

        var policy = new GetSignaturePolicyQueryValidator();
        Assert.True(policy.Validate(new GetSignaturePolicyQuery("quote", 10m)).IsValid);
        Assert.Contains("document_type", policy.Validate(new GetSignaturePolicyQuery(null, null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("document_type", policy.Validate(new GetSignaturePolicyQuery("memo", null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("amount", policy.Validate(new GetSignaturePolicyQuery("quote", -1m)).Errors.Select(e => e.PropertyName));
        Assert.Contains("amount", policy.Validate(new GetSignaturePolicyQuery("quote", 1_000_000_000_000m)).Errors.Select(e => e.PropertyName));

        var preview = new PreviewSignableDocumentQueryValidator();
        Assert.True(preview.Validate(new PreviewSignableDocumentQuery("quote", Guid.NewGuid(), "de-CH")).IsValid);
        Assert.Contains("signable_type", preview.Validate(new PreviewSignableDocumentQuery(null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("signable_id", preview.Validate(new PreviewSignableDocumentQuery("quote", null, null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("signable_type", preview.Validate(new PreviewSignableDocumentQuery("upload", Guid.NewGuid(), null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("signable_type", preview.Validate(new PreviewSignableDocumentQuery("memo", Guid.NewGuid(), null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("locale", preview.Validate(new PreviewSignableDocumentQuery("quote", Guid.NewGuid(), "xx")).Errors.Select(e => e.PropertyName));
    }

    /// <summary>The errors of the configuration have a code, a field and the parameters their translations need.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("signature_provider_not_found", SignatureErrors.ProviderConfigNotFound().Code);
        Assert.Equal("signature_template_not_found", SignatureErrors.TemplateRecordNotFound().Code);
        Assert.Equal("signature_provider_in_use", SignatureErrors.ProviderInUse().Code);
        Assert.Equal("signature_default_provider_inactive", SignatureErrors.DefaultProviderInactive().Code);
        Assert.Equal("signature_certificate_unreadable", SignatureErrors.CertificateUnreadable().Code);
        Assert.Equal("swisscom", SignatureErrors.ProviderNotSupported("swisscom").Parameters["provider"]);
        Assert.Equal("is_default", SignatureErrors.DefaultProviderInactive().Field);
    }

    private static SaveSignatureProviderCommand Provider() => new(
        Id: null,
        Provider: "native",
        Jurisdiction: "BOTH",
        Name: "Main",
        Credentials: null,
        BaseUrl: "https://sign.example.test",
        Endpoints: null,
        IsSandbox: true,
        IsActive: true,
        IsDefault: false,
        Certificate: null,
        CertificatePassword: null);

    private static SaveSignatureTemplateCommand Save() => new(
        Id: null,
        Name: "Contracts",
        DocumentType: "contract_agreement",
        RequiredLevel: "FEA",
        Jurisdiction: "eIDAS",
        ProviderConfigId: null,
        RoutingMode: "sequential",
        ExpirationDays: 14,
        ReminderDays: [3, 1],
        MinAmount: null,
        AmountCurrency: null,
        IsActive: true);

    private static SignatureTemplate Template(string name, string type, string level, decimal? minAmount, bool active = true) =>
        new() { Name = name, DocumentType = type, RequiredLevel = level, MinAmount = minAmount, IsActive = active };

    private static SignatureProviderConfig Config(string name, string provider, string jurisdiction, bool isDefault = false, bool active = true) =>
        new() { Name = name, Provider = provider, Jurisdiction = jurisdiction, IsDefault = isDefault, IsActive = active };

    private static IRepository<SignatureTemplate> Templates(params SignatureTemplate[] rows) => Repository(rows);

    private static IRepository<SignatureProviderConfig> Configs(params SignatureProviderConfig[] rows) => Repository(rows);

    private static IRepository<T> Repository<T>(T[] rows)
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        var mock = new Mock<IRepository<T>>();
        _ = mock.Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>()))
            .Returns<Expression<Func<T, bool>>?, CancellationToken>((predicate, _) => Task.FromResult<IReadOnlyList<T>>([.. predicate is null ? rows : rows.Where(predicate.Compile())]));
        _ = mock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns<Guid, CancellationToken>((id, _) => Task.FromResult(rows.FirstOrDefault(row => row.Id == id)));
        return mock.Object;
    }

    private static ISecretProtector Protector()
    {
        var mock = new Mock<ISecretProtector>();
        _ = mock.Setup(p => p.Protect(It.IsAny<string>())).Returns<string>(text => "p:" + text);
        _ = mock.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(text => text[2..]);
        return mock.Object;
    }

    private static ISecretProtector Throwing()
    {
        var mock = new Mock<ISecretProtector>();
        _ = mock.Setup(p => p.Unprotect(It.IsAny<string>())).Throws(new CryptographicException("bad key"));
        return mock.Object;
    }
}
