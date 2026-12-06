// <copyright file="SaveFreeTradeAgreementCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.TradeAgreements;

public sealed class SaveFreeTradeAgreementCommandValidatorTests
{
    private readonly InMemoryRepository<FreeTradeAgreement> _agreements = new();

    [Fact]
    public async Task Create_ValidPayload_Passes() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Create_EmptyPayload_ReportsEveryRequiredField()
    {
        var result = await Validate(new SaveFreeTradeAgreementCommand());

        Assert.Equal(
            ["code", "declaration_templates", "declaration_templates_no_auth", "name", "partner_countries", "proof_types"],
            ErrorFields(result));
    }

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await Validate(new SaveFreeTradeAgreementCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Code_LengthIsLimited()
    {
        Assert.True((await Validate(Valid() with { Code = Set<string?>(new string('c', 255)) })).IsValid);
        Assert.Equal(["code"], ErrorFields(await Validate(Valid() with { Code = Set<string?>(new string('c', 256)) })));
    }

    [Fact]
    public async Task Code_MustBeUnique()
    {
        var existing = new FreeTradeAgreement("EU-CH");
        _agreements.Items.Add(existing);

        Assert.Equal(["code"], ErrorFields(await Validate(Valid())));
        Assert.True((await Validate(new SaveFreeTradeAgreementCommand(existing.Id) { Code = Set<string?>("EU-CH") })).IsValid);
    }

    [Fact]
    public async Task Maps_MustNotBeEmptyWhenSupplied()
    {
        var empty = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>());
        var update = new SaveFreeTradeAgreementCommand(Guid.NewGuid());

        Assert.Equal(["name"], ErrorFields(await Validate(update with { Name = empty })));
        Assert.Equal(["declaration_templates"], ErrorFields(await Validate(update with { DeclarationTemplates = empty })));
        Assert.Equal(["declaration_templates_no_auth"], ErrorFields(await Validate(update with { DeclarationTemplatesNoAuth = Set<IReadOnlyDictionary<string, string?>?>(null) })));
    }

    [Fact]
    public async Task PartnerCountries_NullOrTooFewOrMalformed_Fail()
    {
        var update = new SaveFreeTradeAgreementCommand(Guid.NewGuid());

        Assert.Equal(["partner_countries"], ErrorFields(await Validate(update with { PartnerCountries = Set<IReadOnlyList<string>?>(null) })));
        Assert.Equal(["partner_countries"], ErrorFields(await Validate(update with { PartnerCountries = Set<IReadOnlyList<string>?>(["IT"]) })));
        Assert.Equal(
            ["partner_countries.1", "partner_countries.2"],
            ErrorFields(await Validate(update with { PartnerCountries = Set<IReadOnlyList<string>?>(["IT", "it", "ITA"]) })));
        Assert.True((await Validate(update with { PartnerCountries = Set<IReadOnlyList<string>?>(["IT", "CH"]) })).IsValid);
    }

    [Fact]
    public async Task ProofTypes_NullOrEmptyOrTooLong_Fail()
    {
        var update = new SaveFreeTradeAgreementCommand(Guid.NewGuid());

        Assert.Equal(["proof_types"], ErrorFields(await Validate(update with { ProofTypes = Set<IReadOnlyList<string>?>(null) })));
        Assert.Equal(["proof_types"], ErrorFields(await Validate(update with { ProofTypes = Set<IReadOnlyList<string>?>([]) })));
        Assert.Equal(["proof_types.1"], ErrorFields(await Validate(update with { ProofTypes = Set<IReadOnlyList<string>?>(["EUR.1", new string('p', 51)]) })));
        Assert.True((await Validate(update with { ProofTypes = Set<IReadOnlyList<string>?>(["EUR.1", new string('p', 50)]) })).IsValid);
    }

    [Fact]
    public async Task Thresholds_CannotBeNegative()
    {
        Assert.Equal(["value_threshold_eur"], ErrorFields(await Validate(Valid() with { ValueThresholdEur = Set<decimal?>(-1m) })));
        Assert.Equal(["value_threshold_chf"], ErrorFields(await Validate(Valid() with { ValueThresholdChf = Set<decimal?>(-1m) })));
        Assert.True((await Validate(Valid() with { ValueThresholdEur = Set<decimal?>(0m), ValueThresholdChf = Set<decimal?>(null) })).IsValid);
    }

    [Fact]
    public async Task Flags_CannotBeNullWhenSupplied()
    {
        Assert.Equal(["supports_approved_exporter"], ErrorFields(await Validate(Valid() with { SupportsApprovedExporter = Set<bool?>(null) })));
        Assert.Equal(["supports_rex"], ErrorFields(await Validate(Valid() with { SupportsRex = Set<bool?>(null) })));
        Assert.Equal(["is_active"], ErrorFields(await Validate(Valid() with { IsActive = Set<bool?>(null) })));
        Assert.True((await Validate(Valid() with { SupportsApprovedExporter = Set<bool?>(true), SupportsRex = Set<bool?>(false), IsActive = Set<bool?>(true) })).IsValid);
    }

    private static SaveFreeTradeAgreementCommand Valid()
    {
        var map = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["en"] = "text" });
        return new SaveFreeTradeAgreementCommand
        {
            Code = Set<string?>("EU-CH"),
            Name = map,
            DeclarationTemplates = map,
            DeclarationTemplatesNoAuth = map,
            PartnerCountries = Set<IReadOnlyList<string>?>(["IT", "CH"]),
            ProofTypes = Set<IReadOnlyList<string>?>(["EUR.1"]),
        };
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<FluentValidation.Results.ValidationResult> Validate(SaveFreeTradeAgreementCommand command) =>
        new SaveFreeTradeAgreementCommandValidator(_agreements).ValidateAsync(command);
}
