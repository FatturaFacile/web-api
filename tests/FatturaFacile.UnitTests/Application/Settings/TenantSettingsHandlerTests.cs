// <copyright file="TenantSettingsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Settings;

public sealed class TenantSettingsHandlerTests
{
    private const string QrIban = "CH4431999123000889012";
    private readonly Tenant _tenant = new("Acme", "Acme SA", "CH", "CHF");
    private readonly InMemoryRepository<Tenant> _tenants;
    private readonly Mock<ITenantProvider> _provider = new();
    private readonly Mock<IPostedAccountingChecker> _accounting = new();
    private readonly Mock<ITranslator> _translator = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public TenantSettingsHandlerTests()
    {
        _tenants = new InMemoryRepository<Tenant>(_tenant);
        _provider.SetupGet(p => p.TenantId).Returns(_tenant.Id);
        _accounting.Setup(a => a.HasPostedAccountingDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);
        SetupTranslation(null);
    }

    [Fact]
    public async Task Get_ReturnsTheActiveTenant()
    {
        _tenant.ChangeIban("CH9300762011623852957");
        _tenant.Suspend();
        var handler = new GetTenantSettingsQueryHandler(_tenants, _provider.Object, TestMapper.Create());

        var dto = await handler.Handle(new GetTenantSettingsQuery(), CancellationToken.None);

        Assert.Equal(_tenant.Id, dto.Id);
        Assert.Equal("Acme", dto.Name);
        Assert.Equal("CH", dto.Country);
        Assert.Equal("CH9300762011623852957", dto.Iban);
        Assert.Equal("QRR", dto.DefaultReferenceType);
        Assert.Equal("suspended", dto.Status);
        Assert.Equal("enterprise", dto.PlanCode);
        Assert.Null(dto.Settings);
    }

    [Fact]
    public async Task Get_And_Update_WithoutAnActiveTenant_AreNotFound()
    {
        _provider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetTenantSettingsQueryHandler(_tenants, _provider.Object, TestMapper.Create()).Handle(new GetTenantSettingsQuery(), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => UpdateHandler().Handle(new UpdateTenantSettingsCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task Handlers_RejectNullRequests()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetTenantSettingsQueryHandler(_tenants, _provider.Object, TestMapper.Create()).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => UpdateHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Update_AppliesEverySuppliedField()
    {
        var command = new UpdateTenantSettingsCommand
        {
            Name = Set<string?>("New name"),
            LegalName = Set<string?>("New legal SA"),
            FiscalCode = Set<string?>("RSSMRA80A01H501U"),
            VatNumber = Set<string?>("IT01234567890"),
            UidNumber = Set<string?>("CHE-123.456.788"),
            Country = Set<string?>("IT"),
            DefaultCurrency = Set<string?>("EUR"),
            Iban = Set<string?>("CH9300762011623852957"),
            QrIban = Set<string?>(QrIban),
            QrrPrefix = Set<string?>("123"),
            DefaultReferenceType = Set<string?>("SCOR"),
            QrBillPerforation = Set<string?>("NONE"),
            SdiCode = Set<string?>("ABCDEFG"),
            PecEmail = Set<string?>("acme@pec.it"),
            CustomsApprovedExporterNumber = Set<string?>("CUS"),
            RexExporterNumber = Set<string?>("REX"),
            EoriNumber = Set<string?>("IT12345678901"),
            Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(Map(/*lang=json,strict*/ """{ "regime_fiscale": "RF01" }""")),
        };

        var dto = await UpdateHandler().Handle(command, CancellationToken.None);

        Assert.Equal("New name", dto.Name);
        Assert.Equal("New legal SA", dto.LegalName);
        Assert.Equal("RSSMRA80A01H501U", dto.FiscalCode);
        Assert.Equal("IT01234567890", dto.VatNumber);
        Assert.Equal("CHE-123.456.788", dto.UidNumber);
        Assert.Equal("IT", dto.Country);
        Assert.Equal("EUR", dto.DefaultCurrency);
        Assert.Equal("CH9300762011623852957", dto.Iban);
        Assert.Equal(QrIban, dto.QrIban);
        Assert.Equal("123", dto.QrrPrefix);
        Assert.Equal("SCOR", dto.DefaultReferenceType);
        Assert.Equal("NONE", dto.QrBillPerforation);
        Assert.Equal("ABCDEFG", dto.SdiCode);
        Assert.Equal("acme@pec.it", dto.PecEmail);
        Assert.Equal("CUS", dto.CustomsApprovedExporterNumber);
        Assert.Equal("REX", dto.RexExporterNumber);
        Assert.Equal("IT12345678901", dto.EoriNumber);
        Assert.Equal("RF01", dto.Settings!["regime_fiscale"].GetString());
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_EmptyCommand_ChangesNothing()
    {
        _tenant.ChangeIban("CH9300762011623852957");

        var dto = await UpdateHandler().Handle(new UpdateTenantSettingsCommand(), CancellationToken.None);

        Assert.Equal("Acme", dto.Name);
        Assert.Equal("Acme SA", dto.LegalName);
        Assert.Equal("CH", dto.Country);
        Assert.Equal("CH9300762011623852957", dto.Iban);
        Assert.Null(dto.Settings);
        _accounting.Verify(a => a.HasPostedAccountingDataAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_NullClearsNullableFields_AndLeavesMandatoryOnesUnchanged()
    {
        _tenant.ChangeIban("CH9300762011623852957");
        _tenant.ChangeQrIban(QrIban);
        _tenant.ChangeSdiCode("ABCDEFG");
        _tenant.ChangeEoriNumber("IT12345678901");
        _tenant.SetFiscalIdentifiers("CODE", "VAT", "UID");
        var command = new UpdateTenantSettingsCommand
        {
            Name = Set<string?>(null),
            LegalName = Set<string?>(null),
            Country = Set<string?>(null),
            DefaultCurrency = Set<string?>(null),
            DefaultReferenceType = Set<string?>(null),
            QrBillPerforation = Set<string?>(null),
            Iban = Set<string?>(null),
            QrIban = Set<string?>(null),
            SdiCode = Set<string?>(null),
            EoriNumber = Set<string?>(null),
            FiscalCode = Set<string?>(null),
            Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(null),
        };

        var dto = await UpdateHandler().Handle(command, CancellationToken.None);

        Assert.Equal("Acme", dto.Name);
        Assert.Equal("CH", dto.Country);
        Assert.Equal("CHF", dto.DefaultCurrency);
        Assert.Equal("QRR", dto.DefaultReferenceType);
        Assert.Equal("DASHED_LINE_WITH_SCISSORS", dto.QrBillPerforation);
        Assert.Null(dto.Iban);
        Assert.Null(dto.QrIban);
        Assert.Null(dto.SdiCode);
        Assert.Null(dto.EoriNumber);
        Assert.Null(dto.FiscalCode);
        Assert.Equal("VAT", dto.VatNumber);
        Assert.Equal("UID", dto.UidNumber);
        Assert.NotNull(dto.Settings);
        Assert.Empty(dto.Settings);
    }

    [Fact]
    public async Task Update_OnlyOneOfTheNames_KeepsTheOther()
    {
        var dto = await UpdateHandler().Handle(new UpdateTenantSettingsCommand { LegalName = Set<string?>("Only legal SA") }, CancellationToken.None);

        Assert.Equal("Acme", dto.Name);
        Assert.Equal("Only legal SA", dto.LegalName);
    }

    [Fact]
    public async Task Update_Settings_AreMergedAndTheReservedKeysSurvive()
    {
        await UpdateHandler().Handle(
            new UpdateTenantSettingsCommand { Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(Map(/*lang=json,strict*/ """{ "a": 1, "preferences": { "x": 1 } }""")) },
            CancellationToken.None);

        var dto = await UpdateHandler().Handle(
            new UpdateTenantSettingsCommand { Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(Map(/*lang=json,strict*/ """{ "b": 2, "security": { "two_factor": true } }""")) },
            CancellationToken.None);

        Assert.Equal(["a", "b"], dto.Settings!.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Update_SameCountry_DoesNotConsultTheAccountingData()
    {
        var dto = await UpdateHandler().Handle(new UpdateTenantSettingsCommand { Country = Set<string?>("CH") }, CancellationToken.None);

        Assert.Equal("CH", dto.Country);
        _accounting.Verify(a => a.HasPostedAccountingDataAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_NewCountryWithPostedAccounting_IsRejectedWithTheTranslatedMessage()
    {
        _accounting.Setup(a => a.HasPostedAccountingDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        SetupTranslation("Il paese è bloccato.");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => UpdateHandler().Handle(new UpdateTenantSettingsCommand { Country = Set<string?>("IT"), Name = Set<string?>("Not saved") }, CancellationToken.None));

        Assert.Equal("Il paese è bloccato.", error.Errors["country"].Single());
        Assert.Equal("CH", _tenant.Country);
        Assert.Equal("Acme", _tenant.Name);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_CountryLock_FallsBackToEnglishWithoutATranslation()
    {
        _accounting.Setup(a => a.HasPostedAccountingDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => UpdateHandler().Handle(new UpdateTenantSettingsCommand { Country = Set<string?>("DE") }, CancellationToken.None));

        Assert.Equal("The country cannot be changed once invoices or journal entries exist.", error.Errors["country"].Single());
    }

    [Fact]
    public async Task Update_SameCountryWithPostedAccounting_StillSavesTheOtherFields()
    {
        _accounting.Setup(a => a.HasPostedAccountingDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var dto = await UpdateHandler().Handle(new UpdateTenantSettingsCommand { Country = Set<string?>("CH"), Iban = Set<string?>("CH9300762011623852957") }, CancellationToken.None);

        Assert.Equal("CH9300762011623852957", dto.Iban);
    }

    [Fact]
    public async Task Validator_AcceptsAnEmptyAndAFullValidPayload()
    {
        var validator = Validator();

        Assert.True((await validator.ValidateAsync(new UpdateTenantSettingsCommand())).IsValid);
        Assert.True((await validator.ValidateAsync(new UpdateTenantSettingsCommand
        {
            Name = Set<string?>(new string('n', 255)),
            LegalName = Set<string?>("Legal"),
            FiscalCode = Set<string?>(new string('f', 16)),
            VatNumber = Set<string?>("01234567890"),
            UidNumber = Set<string?>(new string('u', 20)),
            Country = Set<string?>("US"),
            DefaultCurrency = Set<string?>("USD"),
            Iban = Set<string?>(new string('1', 34)),
            QrIban = Set<string?>(QrIban),
            QrrPrefix = Set<string?>("1"),
            DefaultReferenceType = Set<string?>("NON"),
            QrBillPerforation = Set<string?>("DASHED_LINE"),
            SdiCode = Set<string?>("0000000"),
            PecEmail = Set<string?>("a@b.it"),
            CustomsApprovedExporterNumber = Set<string?>(new string('c', 50)),
            RexExporterNumber = Set<string?>(new string('r', 50)),
            EoriNumber = Set<string?>("CHE123456788"),
            Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(Map(/*lang=json,strict*/ """{ "regime_fiscale": "RF20", "enasarco_agent_type": "multi_mandate", "free": [1] }""")),
        })).IsValid);
        Assert.True((await validator.ValidateAsync(new UpdateTenantSettingsCommand
        {
            Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(Map(/*lang=json,strict*/ """{ "regime_fiscale": null, "enasarco_agent_type": null }""")),
            QrIban = Set<string?>(null),
            VatNumber = Set<string?>(null),
        })).IsValid);
    }

    [Fact]
    public async Task Validator_RejectsEveryInvalidField()
    {
        var command = new UpdateTenantSettingsCommand
        {
            Name = Set<string?>(new string('n', 256)),
            LegalName = Set<string?>(new string('n', 256)),
            FiscalCode = Set<string?>(new string('f', 17)),
            VatNumber = Set<string?>(new string('v', 31)),
            UidNumber = Set<string?>(new string('u', 21)),
            Country = Set<string?>("it"),
            DefaultCurrency = Set<string?>("EU"),
            Iban = Set<string?>(new string('1', 35)),
            QrIban = Set<string?>("CH9300762011623852957"),
            QrrPrefix = Set<string?>("1234567"),
            DefaultReferenceType = Set<string?>("qrr"),
            QrBillPerforation = Set<string?>("DASHED"),
            SdiCode = Set<string?>("ABCDEF"),
            PecEmail = Set<string?>("nope"),
            CustomsApprovedExporterNumber = Set<string?>(new string('c', 51)),
            RexExporterNumber = Set<string?>(new string('r', 51)),
            EoriNumber = Set<string?>("XX"),
            Settings = Set<IReadOnlyDictionary<string, JsonElement>?>(Map(/*lang=json,strict*/ """{ "regime_fiscale": "RF03", "enasarco_agent_type": 5 }""")),
        };

        var result = await Validator().ValidateAsync(command);

        Assert.Equal(
            [
                "country", "customs_approved_exporter_number", "default_currency", "default_reference_type", "eori_number", "fiscal_code", "iban",
                "legal_name", "name", "pec_email", "qr_bill_perforation", "qr_iban", "qrr_prefix", "rex_exporter_number", "sdi_code",
                "settings.enasarco_agent_type", "settings.regime_fiscale", "uid_number", "vat_number",
            ],
            result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validator_CountryPresentButNull_IsRequired()
    {
        var result = await Validator().ValidateAsync(new UpdateTenantSettingsCommand { Country = Set<string?>(null) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "country", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validator_QrIbanMessage_IsTranslated()
    {
        SetupTranslation("QR-IBAN non valido");

        var result = await Validator().ValidateAsync(new UpdateTenantSettingsCommand { QrIban = Set<string?>("CH9300762011623852957") });

        Assert.Equal("QR-IBAN non valido", result.Errors.Single(e => string.Equals(e.PropertyName, "qr_iban", StringComparison.Ordinal)).ErrorMessage);
    }

    [Fact]
    public async Task Validator_QrIbanMessage_FallsBackToEnglish()
    {
        var result = await Validator().ValidateAsync(new UpdateTenantSettingsCommand { QrIban = Set<string?>("CH9300762011623852957") });

        Assert.StartsWith("The QR-IBAN is not valid", result.Errors.Single(e => string.Equals(e.PropertyName, "qr_iban", StringComparison.Ordinal)).ErrorMessage, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("IT01234567890", false)]
    [InlineData("it 012.345-67890", false)]
    [InlineData("01234567890", false)]
    [InlineData("ITFOREIGN", true)]
    [InlineData("99999999999", true)]
    public async Task Validator_VatNumberMustNotBelongToAnotherTenant(string vat, bool available)
    {
        var other = new Tenant("Other", "Other SA");
        other.SetFiscalIdentifiers(null, "IT 01234567890", null);
        var repository = new InMemoryRepository<Tenant>(_tenant, other, new Tenant("Without vat", "Without vat SA"));

        var result = await Validator(repository).ValidateAsync(new UpdateTenantSettingsCommand { VatNumber = Set<string?>(vat) });

        Assert.Equal(available, result.IsValid);
        if (!available)
        {
            Assert.Equal("The vat number has already been taken.", result.Errors.Single().ErrorMessage);
        }
    }

    [Fact]
    public async Task Validator_TheTenantsOwnVatNumber_IsAvailable()
    {
        _tenant.SetFiscalIdentifiers(null, "IT01234567890", null);

        var result = await Validator().ValidateAsync(new UpdateTenantSettingsCommand { VatNumber = Set<string?>("01234567890") });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validator_PunctuationOnlyVatNumber_ComparesAsEmpty()
    {
        var result = await Validator().ValidateAsync(new UpdateTenantSettingsCommand { VatNumber = Set<string?>("- . -") });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validator_RejectsANullTranslator()
    {
        await Task.CompletedTask;
        Assert.Throws<ArgumentNullException>(() => new UpdateTenantSettingsCommandValidator(_tenants, _provider.Object, null!));
    }

    [Fact]
    public void Mapping_ExposesTheTenantProfile()
    {
        var dto = TestMapper.Create().Map<TenantSettingsDto>(_tenant);

        Assert.Equal(_tenant.Id, dto.Id);
        Assert.Equal("active", dto.Status);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static Dictionary<string, JsonElement> Map(string json) =>
        JsonElement.Parse(json).Deserialize<Dictionary<string, JsonElement>>() ?? [];

    private void SetupTranslation(string? text) =>
        _translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(text);

    private UpdateTenantSettingsCommandHandler UpdateHandler() =>
        new(_tenants, _provider.Object, _accounting.Object, _translator.Object, _unitOfWork.Object, TestMapper.Create());

    private UpdateTenantSettingsCommandValidator Validator(InMemoryRepository<Tenant>? repository = null) =>
        new(repository ?? _tenants, _provider.Object, _translator.Object);
}
