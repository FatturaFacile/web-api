// <copyright file="SaveLedgerAccountMappingCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveLedgerAccountMappingCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAValidCommand()
    {
        var result = await CreateValidator().ValidateAsync(Valid(_harness.AddAccount("1000").Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheSourceAndTheTargetFields()
    {
        var result = await CreateValidator().ValidateAsync(new SaveLedgerAccountMappingCommand());

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("source_account_id", fields);
        Assert.Contains("target_standard", fields);
        Assert.Contains("target_account_code", fields);
        Assert.Contains("target_account_name", fields);
    }

    [Fact]
    public async Task Validate_RejectsUnknownAccounts()
    {
        var result = await CreateValidator().ValidateAsync(Valid(Guid.NewGuid()) with { TargetAccountId = Guid.NewGuid() });

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("source_account_id", fields);
        Assert.Contains("target_account_id", fields);
    }

    [Fact]
    public async Task Validate_AcceptsAnExistingTarget()
    {
        var source = _harness.AddAccount("1000");
        var target = _harness.AddAccount("2000");

        var result = await CreateValidator().ValidateAsync(Valid(source.Id) with { TargetAccountId = target.Id });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsTooLongTexts()
    {
        var long50 = new string('x', LedgerAccountMapping.CodeMaxLength + 1);
        var command = Valid(_harness.AddAccount("1000").Id) with
        {
            SourceStandard = long50,
            TargetStandard = long50,
            TargetAccountCode = long50,
            TargetAccountName = new string('x', LedgerAccountMapping.NameMaxLength + 1),
            Notes = new string('x', LedgerAccountMapping.NotesMaxLength + 1),
        };

        var result = await CreateValidator().ValidateAsync(command);

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("source_standard", fields);
        Assert.Contains("target_standard", fields);
        Assert.Contains("target_account_code", fields);
        Assert.Contains("target_account_name", fields);
        Assert.Contains("notes", fields);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownMappingType()
    {
        var result = await CreateValidator().ValidateAsync(Valid(_harness.AddAccount("1000").Id) with { MappingType = "bogus" });

        Assert.Equal(["mapping_type"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.001)]
    [InlineData(100.01)]
    public async Task Validate_RejectsAnAllocationOutOfRange(double allocation)
    {
        var result = await CreateValidator().ValidateAsync(Valid(_harness.AddAccount("1000").Id) with { AllocationPercentage = Math.Round((decimal)allocation, 8, MidpointRounding.ToEven) });

        Assert.Equal(["allocation_percentage"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(100)]
    public async Task Validate_AcceptsTheAllocationBounds(double allocation)
    {
        var result = await CreateValidator().ValidateAsync(Valid(_harness.AddAccount("1000").Id) with { AllocationPercentage = Math.Round((decimal)allocation, 8, MidpointRounding.ToEven) });

        Assert.True(result.IsValid);
    }

    private static SaveLedgerAccountMappingCommand Valid(Guid sourceId) => new()
    {
        SourceAccountId = sourceId,
        TargetStandard = "it_general_ledger",
        TargetAccountCode = "22.02",
        TargetAccountName = "Cassa",
    };

    private SaveLedgerAccountMappingCommandValidator CreateValidator() => new(_harness.Accounts);
}
