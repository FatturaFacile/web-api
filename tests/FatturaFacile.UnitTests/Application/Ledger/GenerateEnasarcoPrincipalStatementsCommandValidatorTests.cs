// <copyright file="GenerateEnasarcoPrincipalStatementsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GenerateEnasarcoPrincipalStatementsCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsACompleteCommandWithAndWithoutTheTypeList()
    {
        var validator = new GenerateEnasarcoPrincipalStatementsCommandValidator();

        var plain = await validator.ValidateAsync(Valid());
        var listed = await validator.ValidateAsync(Valid() with { AgentTypes = ["single_mandate", "multi_mandate"] });

        Assert.True(plain.IsValid);
        Assert.True(listed.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheYearTheQuarterAndTheAgentType()
    {
        var result = await new GenerateEnasarcoPrincipalStatementsCommandValidator().ValidateAsync(new GenerateEnasarcoPrincipalStatementsCommand());

        Assert.Equal(["agent_type", "quarter", "year"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsValuesOutOfRange()
    {
        var result = await new GenerateEnasarcoPrincipalStatementsCommandValidator().ValidateAsync(Valid() with { Year = 1999, Quarter = 5, AgentType = "other" });

        Assert.Equal(["agent_type", "quarter", "year"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownTypeInTheList()
    {
        var result = await new GenerateEnasarcoPrincipalStatementsCommandValidator().ValidateAsync(Valid() with { AgentTypes = ["single_mandate", "bogus"] });

        Assert.StartsWith("agent_types", Assert.Single(result.Errors).PropertyName, StringComparison.Ordinal);
    }

    private static GenerateEnasarcoPrincipalStatementsCommand Valid() => new() { Year = 2026, Quarter = 1, AgentType = "single_mandate" };
}
