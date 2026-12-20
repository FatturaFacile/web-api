// <copyright file="PagoPaValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PagoPa;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>The rules the requests of PagoPA are checked against before anything is stored.</summary>
public sealed class PagoPaValidatorsTests
{
    private const string Iban = "IT60X0542811101000000123456";

    private static readonly SavePagoPaConfigCommandValidator ConfigValidator = new();
    private static readonly CreatePagoPaDebtPositionCommandValidator PositionValidator = new();
    private static readonly PublishPagoPaDebtPositionsCommandValidator PublishValidator = new();

    /// <summary>A complete configuration passes, and so does an update that sends nothing.</summary>
    [Fact]
    public void Config_AcceptsACompleteRequestAndAnEmptyUpdate()
    {
        Assert.Empty(Failed(ConfigValidator, ValidConfig()));
        Assert.Empty(Failed(ConfigValidator, new SavePagoPaConfigCommand { Id = Guid.NewGuid() }));
    }

    /// <summary>The fields a configuration needs are required on creation, and on update only when sent as null.</summary>
    [Fact]
    public void Config_RequiresTheIdentityOfTheCreditor()
    {
        var created = Failed(ConfigValidator, new SavePagoPaConfigCommand());
        var erased = Failed(ConfigValidator, new SavePagoPaConfigCommand { Id = Guid.NewGuid(), CreditorName = Text(null), AuxDigit = Text(null) });

        Assert.Equal(["aux_digit", "creditor_fiscal_code", "creditor_name", "intermediary_id", "station_id"], created);
        Assert.Equal(["aux_digit", "creditor_name"], erased);
    }

    /// <summary>The formats and the lengths are checked, and an explicit null is not a value for a field that cannot be empty.</summary>
    [Fact]
    public void Config_ChecksFormatsAndLengths()
    {
        var command = ValidConfig() with
        {
            CreditorFiscalCode = Text("123"),
            CreditorName = Text(new string('n', 161)),
            StationId = Text(new string('s', 41)),
            ApplicationCode = Text(null),
            AuxDigit = Text("9"),
            SegregationCode = Text("1"),
            CbillCode = Text("TOO-LONG-CODE"),
            Transport = Text("ftp"),
            Provider = Text(null),
            GpdBaseUrl = Text("http://insecure.example.test"),
            AcaBaseUrl = Text("not a url"),
            FdrBaseUrl = Text("https://" + new string('a', 260)),
            ApiKey = Text(new string('k', 501)),
            MtlsCertificatePem = Text(new string('c', 20001)),
            AppIoServiceId = Text(new string('i', 81)),
            DefaultIban = Text("12"),
            SecondaryIban = Text("XX"),
            IsActive = new Optional<bool?>(null),
            WebhookSecret = Text("short"),
        };

        var failures = Failed(ConfigValidator, command);

        Assert.Equal(
            [
                "aca_base_url", "api_key", "app_io_service_id", "application_code", "aux_digit", "cbill_code", "creditor_fiscal_code", "creditor_name",
                "default_iban", "fdr_base_url", "gpd_base_url", "is_active", "mtls_certificate_pem", "provider", "secondary_iban", "segregation_code",
                "station_id", "transport", "webhook_secret",
            ],
            failures);
    }

    /// <summary>A webhook secret that is too long is refused, and a null one erases the secret.</summary>
    [Fact]
    public void Config_ChecksTheWebhookSecret()
    {
        Assert.Equal(["webhook_secret"], Failed(ConfigValidator, ValidConfig() with { WebhookSecret = Text(new string('w', 201)) }));
        Assert.Empty(Failed(ConfigValidator, ValidConfig() with { WebhookSecret = Text(null) }));
        Assert.Empty(Failed(ConfigValidator, ValidConfig() with { WebhookSecret = Text("0123456789abcdef") }));
    }

    /// <summary>At most four split rules are accepted, and each is checked.</summary>
    [Fact]
    public void Config_ChecksTheSplitRules()
    {
        var tooMany = Enumerable.Repeat(Split(Iban, "primary"), 5).ToArray();
        var broken = new[]
        {
            Split(iban: null, kind: null),
            Split("bad", "other", percentage: 100m, cents: 1.5m),
            Split(Iban, "tefa", percentage: 0m, cents: 0m, label: new string('l', 81)),
            Split(Iban, "secondary", percentage: 12.5m, cents: 100m),
        };

        Assert.Equal(["split_rules"], Failed(ConfigValidator, ValidConfig() with { SplitRules = new Optional<IReadOnlyList<PagoPaSplitInput>?>(tooMany) }));
        Assert.Equal(
            [
                "split_rules.0.iban", "split_rules.0.kind", "split_rules.1.amount_cents", "split_rules.1.iban", "split_rules.1.kind", "split_rules.1.percentage",
                "split_rules.2.amount_cents", "split_rules.2.label", "split_rules.2.percentage",
            ],
            Failed(ConfigValidator, ValidConfig() with { SplitRules = new Optional<IReadOnlyList<PagoPaSplitInput>?>(broken) }));
        Assert.Empty(Failed(ConfigValidator, ValidConfig() with { SplitRules = new Optional<IReadOnlyList<PagoPaSplitInput>?>(value: null) }));
    }

    /// <summary>A debt position needs a configuration, and a debtor, an amount and a due date unless an invoice gives them.</summary>
    [Fact]
    public void DebtPosition_NeedsADebtorAnAmountAndADueDateWithoutAnInvoice()
    {
        var empty = Failed(PositionValidator, new CreatePagoPaDebtPositionCommand());
        var fromInvoice = Failed(PositionValidator, new CreatePagoPaDebtPositionCommand { ConfigId = Guid.NewGuid(), InvoiceId = Guid.NewGuid() });
        var fromCustomer = Failed(PositionValidator, new CreatePagoPaDebtPositionCommand { ConfigId = Guid.NewGuid(), CustomerId = Guid.NewGuid(), AmountCents = 100, DueDate = new DateOnly(2026, 6, 1) });

        Assert.Equal(["amount_cents", "config_id", "debtor_full_name", "due_date"], empty);
        Assert.Empty(fromInvoice);
        Assert.Empty(fromCustomer);
    }

    /// <summary>The amounts, the lengths and the dates of a debt position are checked.</summary>
    [Fact]
    public void DebtPosition_ChecksTheFields()
    {
        var command = new CreatePagoPaDebtPositionCommand
        {
            ConfigId = Guid.NewGuid(),
            DebtorFiscalCode = "abc",
            DebtorFullName = new string('d', 161),
            AmountCents = 0.5m,
            Causale = new string('c', 141),
            DueDate = new DateOnly(2026, 6, 10),
            ValidityDate = new DateOnly(2026, 6, 1),
        };

        Assert.Equal(["amount_cents", "causale", "debtor_fiscal_code", "debtor_full_name", "validity_date"], Failed(PositionValidator, command));
        Assert.Equal(["amount_cents"], Failed(PositionValidator, command with { DebtorFiscalCode = null, DebtorFullName = "A", Causale = null, ValidityDate = null, AmountCents = 100_000_000_000m }));
        Assert.Equal(["amount_cents"], Failed(PositionValidator, command with { DebtorFiscalCode = null, DebtorFullName = "A", Causale = null, ValidityDate = null, AmountCents = 0m }));
        Assert.Equal(["debtor_fiscal_code"], Failed(PositionValidator, command with { DebtorFiscalCode = new string('A', 17), DebtorFullName = "A", Causale = null, ValidityDate = null, AmountCents = 100m }));
    }

    /// <summary>A plan has between two and sixty installments, each with an amount and a due date.</summary>
    [Fact]
    public void DebtPosition_ChecksTheInstallments()
    {
        var valid = new CreatePagoPaDebtPositionCommand { ConfigId = Guid.NewGuid(), DebtorFullName = "A", AmountCents = 300, DueDate = new DateOnly(2026, 6, 1) };
        var good = new PagoPaInstallmentInput(new Optional<decimal?>(150m), new Optional<DateOnly?>(new DateOnly(2026, 6, 1)));
        var bad = new PagoPaInstallmentInput(new Optional<decimal?>(value: null), new Optional<DateOnly?>(value: null));
        var fractional = new PagoPaInstallmentInput(new Optional<decimal?>(1.5m), new Optional<DateOnly?>(new DateOnly(2026, 6, 1)));

        Assert.Equal(["installments"], Failed(PositionValidator, valid with { Installments = [good] }));
        Assert.Equal(["installments"], Failed(PositionValidator, valid with { Installments = [.. Enumerable.Repeat(good, 61)] }));
        Assert.Equal(
            ["installments.0.amount_cents", "installments.0.due_date", "installments.2.amount_cents"],
            Failed(PositionValidator, valid with { Installments = [bad, good, fractional] }));
        Assert.Empty(Failed(PositionValidator, valid with { Installments = [good, good] }));
        Assert.Equal(["splits.0.iban", "splits.0.kind"], Failed(PositionValidator, valid with { Splits = [Split(null, null)] }));
    }

    /// <summary>A batch needs a configuration and at least one list, and each list is limited and made of identifiers.</summary>
    [Fact]
    public void Publish_ChecksTheBatch()
    {
        var one = new List<Guid?> { Guid.NewGuid() };

        Assert.Equal(["config_id", "ids", "invoice_ids"], Failed(PublishValidator, new PublishPagoPaDebtPositionsCommand(null, null, null, NotifyAppIo: false)));
        Assert.Equal(["ids", "invoice_ids"], Failed(PublishValidator, new PublishPagoPaDebtPositionsCommand(Guid.NewGuid(), [], [], NotifyAppIo: false)));
        Assert.Empty(Failed(PublishValidator, new PublishPagoPaDebtPositionsCommand(Guid.NewGuid(), one, null, NotifyAppIo: true)));
        Assert.Empty(Failed(PublishValidator, new PublishPagoPaDebtPositionsCommand(Guid.NewGuid(), null, one, NotifyAppIo: false)));
        Assert.Equal(
            ["ids", "invoice_ids.1"],
            Failed(PublishValidator, new PublishPagoPaDebtPositionsCommand(Guid.NewGuid(), [.. Enumerable.Range(0, 201).Select(_ => (Guid?)Guid.NewGuid())], [Guid.NewGuid(), null], NotifyAppIo: false)));
    }

    private static Optional<string?> Text(string? value) => new(value);

    private static PagoPaSplitInput Split(string? iban, string? kind, decimal? percentage = null, decimal? cents = null, string? label = null) =>
        new(Text(iban), Text(label), Text(kind), new Optional<decimal?>(percentage), new Optional<decimal?>(cents));

    private static string[] Failed<T>(AbstractValidator<T> validator, T command) =>
        [.. validator.Validate(command).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static SavePagoPaConfigCommand ValidConfig() => new()
    {
        CreditorFiscalCode = Text("12345678901"),
        CreditorName = Text("Creditor SRL"),
        StationId = Text("STATION01"),
        IntermediaryId = Text("INTERMEDIARY"),
        AuxDigit = Text("3"),
        SegregationCode = Text("01"),
    };
}
