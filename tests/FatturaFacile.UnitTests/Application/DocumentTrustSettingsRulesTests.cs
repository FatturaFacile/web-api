// <copyright file="DocumentTrustSettingsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The retention rules, the settings validators, the signing validators and the seal validators of the preservation archive.</summary>
public sealed class DocumentTrustSettingsRulesTests
{
    private static readonly GridRequest Grid = new();

    /// <summary>The retention counts the given years from the end of the period, or from today.</summary>
    [Fact]
    public void Retention_CountsTheYears()
    {
        var today = new DateOnly(2026, 3, 1);

        Assert.Equal(new DateOnly(2031, 12, 31), PreservationRetention.Until(new DateOnly(2026, 12, 31), today, 5));
        Assert.Equal(new DateOnly(2029, 3, 1), PreservationRetention.Until(periodTo: null, today, 3));
        Assert.Equal(new DateOnly(2036, 3, 1), PreservationRetention.Until(periodTo: null, today));
    }

    /// <summary>The years of the settings are read back without the values that are not whole years in range.</summary>
    [Fact]
    public void Store_ReadsAndWritesTheYears()
    {
        var setting = new PreservationSetting { RetentionYearsJson = /*lang=json,strict*/ """{"sales_invoice":12,"payslip":0,"vat_register":101,"other":"5","journal_book":2.5,"dms_document":100}""" };

        var years = PreservationSettingsStore.YearsOf(setting);

        Assert.Equal(new Dictionary<string, int> { ["sales_invoice"] = 12, ["dms_document"] = 100 }, years);
        Assert.Empty(PreservationSettingsStore.YearsOf(null));
        Assert.Empty(PreservationSettingsStore.YearsOf(new PreservationSetting()));
        Assert.Empty(PreservationSettingsStore.YearsOf(new PreservationSetting { RetentionYearsJson = "{broken" }));
        Assert.Empty(PreservationSettingsStore.YearsOf(new PreservationSetting { RetentionYearsJson = "null" }));
        Assert.Null(PreservationSettingsStore.WriteYears(new Dictionary<string, int>()));
        Assert.Equal(/*lang=json,strict*/ """{"a":1,"b":2}""", PreservationSettingsStore.WriteYears(new Dictionary<string, int> { ["b"] = 2, ["a"] = 1 }));
        Assert.Throws<ArgumentNullException>(() => PreservationSettingsStore.WriteYears(null!));
    }

    /// <summary>The settings view gives every class its years, tells the default and hides the credentials.</summary>
    [Fact]
    public void Presenter_ShowsTheEffectiveYears()
    {
        var empty = PreservationSettingsPresenter.Present(null);
        var confirmedAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var full = PreservationSettingsPresenter.Present(new PreservationSetting
        {
            RetentionYearsJson = /*lang=json,strict*/ """{"payslip":7}""",
            RetentionConfirmedAt = confirmedAt,
            Notes = "ok",
            TsaUrl = "https://tsa.example.test/",
            TsaUsername = "protected-user",
            TsaPassword = "protected-password",
            TsaProviderName = "Example",
            TsaDeclaredQualified = true,
        });

        Assert.Equal(PreservationDocumentClasses.All.Count, empty.RetentionYears.Count);
        Assert.All(empty.RetentionYears.Values, years => Assert.Equal(10, years));
        Assert.False(empty.ConfirmedByAccountant);
        Assert.False(empty.Timestamp.Enabled);
        Assert.False(empty.Timestamp.HasUsername);
        Assert.False(empty.Timestamp.HasPassword);
        Assert.Equal(7, full.RetentionYears["payslip"]);
        Assert.Equal(10, full.RetentionYears["sales_invoice"]);
        Assert.Equal(7, full.ConfiguredYears["payslip"]);
        Assert.True(full.ConfirmedByAccountant);
        Assert.Equal(confirmedAt, full.RetentionConfirmedAt);
        Assert.Equal("ok", full.Notes);
        Assert.True(full.Timestamp.Enabled);
        Assert.True(full.Timestamp.HasUsername);
        Assert.True(full.Timestamp.HasPassword);
        Assert.True(full.Timestamp.TsaDeclaredQualified);
        Assert.Equal("Example", full.Timestamp.TsaProviderName);
    }

    /// <summary>The settings validator checks the classes, the years, the lengths and the address of the authority.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SaveSettings_ChecksTheFields()
    {
        var validator = new SavePreservationSettingsCommandValidator(new FakeHostChecker());
        var none = new SavePreservationSettingsCommand();

        Assert.True((await validator.ValidateAsync(none)).IsValid);
        Assert.True((await validator.ValidateAsync(none with { RetentionYears = Years(new Dictionary<string, int?> { ["sales_invoice"] = 1, ["other"] = 100 }) })).IsValid);
        Assert.True((await validator.ValidateAsync(none with { RetentionYears = new Optional<IReadOnlyDictionary<string, int?>?>(value: null) })).IsValid);
        Assert.True((await validator.ValidateAsync(none with { Timestamp = new Optional<PreservationTimestampInput?>(value: null) })).IsValid);
        Assert.True((await validator.ValidateAsync(none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = Text("https://tsa.example.test/stamp") }) })).IsValid);
        Assert.True((await validator.ValidateAsync(none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = new Optional<string?>(value: null) }) })).IsValid);

        Assert.Equal("retention_years.letters", await FieldAsync(validator, none with { RetentionYears = Years(new Dictionary<string, int?> { ["letters"] = 5 }) }));
        Assert.Equal("retention_years.payslip", await FieldAsync(validator, none with { RetentionYears = Years(new Dictionary<string, int?> { ["payslip"] = null }) }));
        Assert.Equal("retention_years.payslip", await FieldAsync(validator, none with { RetentionYears = Years(new Dictionary<string, int?> { ["payslip"] = 0 }) }));
        Assert.Equal("retention_years.payslip", await FieldAsync(validator, none with { RetentionYears = Years(new Dictionary<string, int?> { ["payslip"] = 101 }) }));
        Assert.Equal("notes", await FieldAsync(validator, none with { Notes = Text(new string('n', 1001)) }));
        Assert.Equal("timestamp.tsa_url", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = Text("http://tsa.example.test/") }) }));
        Assert.Equal("timestamp.tsa_url", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = Text("https://user:pw@tsa.example.test/") }) }));
        Assert.Equal("timestamp.tsa_url", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = Text("https://tsa.example.test/a b") }) }));
        Assert.Equal("timestamp.tsa_url", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = Text("https://private.example.test/") }) }));
        Assert.Equal("timestamp.tsa_url", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUrl = Text("https://tsa.example.test/" + new string('a', 2048)) }) }));
        Assert.Equal("timestamp.tsa_username", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaUsername = Text(new string('u', 256)) }) }));
        Assert.Equal("timestamp.tsa_password", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaPassword = Text(new string('p', 256)) }) }));
        Assert.Equal("timestamp.tsa_provider_name", await FieldAsync(validator, none with { Timestamp = Stamp(new PreservationTimestampInput { TsaProviderName = Text(new string('n', 121)) }) }));
        Assert.Throws<ArgumentNullException>(() => new SavePreservationSettingsCommandValidator(null!));
    }

    /// <summary>The signing settings need a known driver and, for cades, the certificate and the key.</summary>
    [Fact]
    public void SaveSigningSettings_ChecksTheFields()
    {
        var validator = new SaveDocumentSigningSettingsCommandValidator();

        Assert.True(validator.Validate(new SaveDocumentSigningSettingsCommand("local", null, null, null)).IsValid);
        Assert.True(validator.Validate(new SaveDocumentSigningSettingsCommand("cades", "cert", "key", "pass")).IsValid);
        Assert.Equal("driver", Assert.Single(validator.Validate(new SaveDocumentSigningSettingsCommand(null, null, null, null)).Errors).PropertyName);
        Assert.Equal("driver", Assert.Single(validator.Validate(new SaveDocumentSigningSettingsCommand("pgp", null, null, null)).Errors).PropertyName);
        Assert.Equal(["certificate", "private_key"], validator.Validate(new SaveDocumentSigningSettingsCommand("cades", " ", null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal("certificate", Assert.Single(validator.Validate(new SaveDocumentSigningSettingsCommand("local", new string('c', 20001), null, null)).Errors).PropertyName);
        Assert.Equal("private_key", Assert.Single(validator.Validate(new SaveDocumentSigningSettingsCommand("local", null, new string('k', 20001), null)).Errors).PropertyName);
        Assert.Equal("passphrase", Assert.Single(validator.Validate(new SaveDocumentSigningSettingsCommand("local", null, null, new string('p', 256))).Errors).PropertyName);
    }

    /// <summary>The view of the signing settings tells when the certificate has expired.</summary>
    [Fact]
    public void SigningPresenter_TellsTheExpiry()
    {
        var now = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        var none = DocumentSigningSettingsPresenter.Present(null, now);
        var valid = DocumentSigningSettingsPresenter.Present(new DocumentSigningSetting { Driver = "cades", Certificate = "c", PrivateKey = "k", Passphrase = "p", CertificateExpiresAt = now.AddDays(1) }, now);
        var expired = DocumentSigningSettingsPresenter.Present(new DocumentSigningSetting { Driver = "cades", CertificateExpiresAt = now }, now);

        Assert.Equal("local", none.Driver);
        Assert.False(none.HasCertificate);
        Assert.False(none.CertificateExpired);
        Assert.True(valid.HasCertificate);
        Assert.True(valid.HasPrivateKey);
        Assert.True(valid.HasPassphrase);
        Assert.False(valid.CertificateExpired);
        Assert.True(expired.CertificateExpired);
        Assert.False(expired.HasCertificate);
    }

    /// <summary>The local seal ties the hash to the company and the document.</summary>
    [Fact]
    public void LocalSeal_TiesTheHashToTheCompanyAndTheDocument()
    {
        var company = Guid.NewGuid();
        var document = Guid.NewGuid();

        Assert.Equal(LocalSealPayload.Build(company, document, "abc"), LocalSealPayload.Build(company, document, "abc"));
        Assert.NotEqual(LocalSealPayload.Build(company, document, "abc"), LocalSealPayload.Build(Guid.NewGuid(), document, "abc"));
        Assert.NotEqual(LocalSealPayload.Build(company, document, "abc"), LocalSealPayload.Build(company, Guid.NewGuid(), "abc"));
        Assert.NotEqual(LocalSealPayload.Build(company, document, "abc"), LocalSealPayload.Build(company, document, "abd"));
    }

    /// <summary>A signature needs a document and, when a type is sent, the document manager type; the list needs the document.</summary>
    [Fact]
    public void Signatures_CheckTheDocument()
    {
        var sign = new SignDocumentCommandValidator();
        var list = new ListDocumentSignaturesQueryValidator();

        Assert.True(sign.Validate(new SignDocumentCommand(null, Guid.NewGuid())).IsValid);
        Assert.True(sign.Validate(new SignDocumentCommand("dms_document", Guid.NewGuid())).IsValid);
        Assert.Equal("document_id", Assert.Single(sign.Validate(new SignDocumentCommand(null, null)).Errors).PropertyName);
        Assert.Equal("document_id", Assert.Single(sign.Validate(new SignDocumentCommand(null, Guid.Empty)).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(sign.Validate(new SignDocumentCommand("invoice", Guid.NewGuid())).Errors).PropertyName);
        Assert.True(list.Validate(new ListDocumentSignaturesQuery(Grid, Guid.NewGuid())).IsValid);
        Assert.Equal("document_id", Assert.Single(list.Validate(new ListDocumentSignaturesQuery(Grid, null)).Errors).PropertyName);
        Assert.Equal("document_id", Assert.Single(list.Validate(new ListDocumentSignaturesQuery(Grid, Guid.Empty)).Errors).PropertyName);
    }

    /// <summary>The journal book seal needs a fiscal year and a period in order.</summary>
    [Fact]
    public void SealJournalBook_ChecksTheFields()
    {
        var validator = new SealJournalBookCommandValidator();
        var year = Guid.NewGuid();

        Assert.True(validator.Validate(new SealJournalBookCommand(year, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new SealJournalBookCommand(year, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), Guid.NewGuid(), Guid.NewGuid())).IsValid);
        Assert.Equal("fiscal_year_id", Assert.Single(validator.Validate(new SealJournalBookCommand(null, null, null, null, null)).Errors).PropertyName);
        Assert.Equal("fiscal_year_id", Assert.Single(validator.Validate(new SealJournalBookCommand(Guid.Empty, null, null, null, null)).Errors).PropertyName);
        Assert.Equal("to", Assert.Single(validator.Validate(new SealJournalBookCommand(year, new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1), null, null)).Errors).PropertyName);
        Assert.Equal("folder_id", Assert.Single(validator.Validate(new SealJournalBookCommand(year, null, null, Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("package_id", Assert.Single(validator.Validate(new SealJournalBookCommand(year, null, null, null, Guid.Empty)).Errors).PropertyName);
    }

    /// <summary>The payslip seal needs a year from 2000 to 2100 and a month.</summary>
    [Fact]
    public void SealPayslips_ChecksTheFields()
    {
        var validator = new SealPayslipsCommandValidator();

        Assert.True(validator.Validate(new SealPayslipsCommand(2026, 3, null, null)).IsValid);
        Assert.True(validator.Validate(new SealPayslipsCommand(2000, 1, Guid.NewGuid(), Guid.NewGuid())).IsValid);
        Assert.True(validator.Validate(new SealPayslipsCommand(2100, 12, null, null)).IsValid);
        Assert.Equal(["year", "month"], validator.Validate(new SealPayslipsCommand(null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal("year", Assert.Single(validator.Validate(new SealPayslipsCommand(1999, 3, null, null)).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(new SealPayslipsCommand(2101, 3, null, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new SealPayslipsCommand(2026, 0, null, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new SealPayslipsCommand(2026, 13, null, null)).Errors).PropertyName);
        Assert.Equal("folder_id", Assert.Single(validator.Validate(new SealPayslipsCommand(2026, 3, Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("package_id", Assert.Single(validator.Validate(new SealPayslipsCommand(2026, 3, null, Guid.Empty)).Errors).PropertyName);
    }

    /// <summary>The errors of the seal and the signatures carry their codes.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("document_signature_not_found", TrustErrors.SignatureNotFound().Code);
        Assert.Equal("document_signing_not_configured", TrustErrors.SigningNotConfigured().Code);
        Assert.Equal("document_signing_certificate_expired", TrustErrors.CertificateExpired().Code);
        Assert.Equal("preservation_seal_class_mismatch", TrustErrors.SealClassMismatch("payslip").Code);
        Assert.Equal("preservation_seal_nothing", TrustErrors.NothingToSeal().Code);
    }

    private static Optional<string?> Text(string value) => new(value);

    private static Optional<IReadOnlyDictionary<string, int?>?> Years(Dictionary<string, int?> values) => new(values);

    private static Optional<PreservationTimestampInput?> Stamp(PreservationTimestampInput input) => new(input);

    private static async Task<string> FieldAsync(SavePreservationSettingsCommandValidator validator, SavePreservationSettingsCommand command) =>
        Assert.Single((await validator.ValidateAsync(command)).Errors).PropertyName;

    private sealed class FakeHostChecker : IOutboundHostChecker
    {
        public Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken) =>
            Task.FromResult(!host.StartsWith("private", StringComparison.Ordinal));
    }
}
