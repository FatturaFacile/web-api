// <copyright file="SaveAccountingTemplateCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveAccountingTemplateCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCreation() =>
        Assert.Empty(await ErrorsAsync(Valid()));

    [Fact]
    public async Task Validate_AcceptsAnEmptyChange() =>
        Assert.Empty(await ErrorsAsync(new SaveAccountingTemplateCommand("en", Guid.NewGuid())));

    [Fact]
    public async Task Validate_RequiresTheCoreFieldsOfACreation()
    {
        var errors = await ErrorsAsync(new SaveAccountingTemplateCommand("en"));

        Assert.Equal(["code", "lines", "names", "parameters"], errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfAChangeThatSendsThemAsNull()
    {
        var command = new SaveAccountingTemplateCommand("en", Guid.NewGuid())
        {
            Code = new Optional<string?>(value: null),
            Names = new Optional<IReadOnlyDictionary<string, string?>?>(value: null),
            Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>(value: null),
            Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>(value: null),
        };

        var errors = await ErrorsAsync(command);

        Assert.Equal(["code", "lines", "names", "parameters"], errors.Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("lower")]
    [InlineData("HAS SPACE")]
    public async Task Validate_RejectsAMalformedCode(string code) =>
        Assert.Equal(["code"], await ErrorsAsync(Valid() with { Code = new Optional<string?>(code) }));

    [Fact]
    public async Task Validate_RejectsATooLongCode() =>
        Assert.Equal(["code"], await ErrorsAsync(Valid() with { Code = new Optional<string?>(new string('A', 51)) }));

    [Fact]
    public async Task Validate_RejectsACodeOfAnotherTemplateOfTheTenant()
    {
        _ = _harness.AddTemplate("TAKEN", _harness.Tenant.Id);

        Assert.Equal(["code"], await ErrorsAsync(Valid() with { Code = new Optional<string?>("TAKEN") }));
    }

    [Fact]
    public async Task Validate_AllowsTheCodeOfTheTemplateItself()
    {
        var own = _harness.AddTemplate("OWN", _harness.Tenant.Id);

        Assert.Empty(await ErrorsAsync(Valid() with { Id = own.Id, Code = new Optional<string?>("OWN") }));
    }

    [Fact]
    public async Task Validate_AllowsACodeThatOnlyASystemTemplateUses()
    {
        _ = _harness.AddTemplate("SYSTEM_CODE", tenantId: null, system: true);

        Assert.Empty(await ErrorsAsync(Valid() with { Code = new Optional<string?>("SYSTEM_CODE") }));
    }

    [Fact]
    public async Task Validate_SkipsTheUniquenessWithoutATenant()
    {
        _ = _harness.AddTemplate("TAKEN", _harness.Tenant.Id);
        _harness.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        Assert.Empty(await ErrorsAsync(Valid() with { Code = new Optional<string?>("TAKEN") }));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownClassifier()
    {
        var command = Valid() with
        {
            Category = new Optional<string?>("other"),
            JournalType = new Optional<string?>("other"),
            LedgerType = new Optional<string?>("other"),
        };

        Assert.Equal(["category", "journal_type", "ledger_type"], (await ErrorsAsync(command)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_ChecksTheNames()
    {
        var names = new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "x", ["de"] = " ", ["en"] = new string('x', 256) };

        var errors = await ErrorsAsync(Valid() with { Names = new Optional<IReadOnlyDictionary<string, string?>?>(names) });

        Assert.Equal(["names.de", "names.en", "names.fr"], errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsEmptyNames()
    {
        var empty = new Dictionary<string, string?>(StringComparer.Ordinal);

        Assert.Equal(["names"], await ErrorsAsync(Valid() with { Names = new Optional<IReadOnlyDictionary<string, string?>?>(empty) }));
    }

    [Fact]
    public async Task Validate_ChecksTheDescriptions()
    {
        var descriptions = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = new string('x', 501), ["it"] = null };

        Assert.Equal(["descriptions.en"], await ErrorsAsync(Valid() with { Descriptions = new Optional<IReadOnlyDictionary<string, string?>?>(descriptions) }));
    }

    [Fact]
    public async Task Validate_ChecksTheParameters()
    {
        var parameters = new List<AccountingTemplateParameterInput>
        {
            new(null, "other"),
            new(new string('a', 51), null),
            new("Bad Key", "rate"),
            new("good", "account"),
        };

        var errors = await ErrorsAsync(Valid() with { Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>(parameters) });

        Assert.Equal(["parameters.0.key", "parameters.0.type", "parameters.1.key", "parameters.1.type", "parameters.2.key"], errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsEmptyParameters()
    {
        var empty = new List<AccountingTemplateParameterInput>();

        Assert.Equal(["parameters"], await ErrorsAsync(Valid() with { Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>(empty) }));
    }

    [Fact]
    public async Task Validate_ChecksTheLines()
    {
        var lines = new List<AccountingTemplateLineInput>
        {
            new(null, null, null, null),
            new(new string('a', 61), "left", "other", new string('x', 256)),
        };

        var errors = await ErrorsAsync(Valid() with { Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>(lines) });

        Assert.Equal(
            ["lines.0.account", "lines.0.amount", "lines.0.side", "lines.1.account", "lines.1.amount", "lines.1.description", "lines.1.side"],
            errors.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_NeedsAtLeastTwoLines()
    {
        var one = new List<AccountingTemplateLineInput> { new("$a", "debit", "amount", null) };
        var none = new List<AccountingTemplateLineInput>();

        Assert.Equal(["lines"], await ErrorsAsync(Valid() with { Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>(one) }));
        Assert.Equal(["lines"], await ErrorsAsync(Valid() with { Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>(none) }));
    }

    private static SaveAccountingTemplateCommand Valid() => new("en")
    {
        Code = new Optional<string?>("VALID_CODE"),
        Names = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "a", ["de"] = "b", ["fr"] = "c", ["en"] = "d" }),
        Parameters = new Optional<IReadOnlyList<AccountingTemplateParameterInput>?>([new("amount", "amount")]),
        Lines = new Optional<IReadOnlyList<AccountingTemplateLineInput>?>([new("$a", "debit", "amount", null), new("$b", "credit", "amount", "Credit")]),
    };

    private async Task<IReadOnlyList<string>> ErrorsAsync(SaveAccountingTemplateCommand command)
    {
        var validator = new SaveAccountingTemplateCommandValidator(_harness.AccountingTemplates, _harness.TenantProvider.Object);
        var result = await validator.ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
