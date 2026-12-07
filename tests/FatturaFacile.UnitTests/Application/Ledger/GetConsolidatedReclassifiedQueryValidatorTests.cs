// <copyright file="GetConsolidatedReclassifiedQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidatedReclassifiedQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsASchemeId()
    {
        var result = await new GetConsolidatedReclassifiedQueryValidator().ValidateAsync(new GetConsolidatedReclassifiedQuery(Guid.NewGuid()) { SchemeId = Guid.NewGuid() });

        Assert.Empty(Properties(result));
    }

    [Fact]
    public async Task Validate_RequiresTheSchemeId()
    {
        var result = await new GetConsolidatedReclassifiedQueryValidator().ValidateAsync(new GetConsolidatedReclassifiedQuery(Guid.NewGuid()));

        Assert.Equal(["scheme_id"], Properties(result));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
