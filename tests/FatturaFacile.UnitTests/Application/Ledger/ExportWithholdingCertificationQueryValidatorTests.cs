// <copyright file="ExportWithholdingCertificationQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportWithholdingCertificationQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAYear()
    {
        var result = await new ExportWithholdingCertificationQueryValidator().ValidateAsync(new ExportWithholdingCertificationQuery(2026));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheYear()
    {
        var result = await new ExportWithholdingCertificationQueryValidator().ValidateAsync(new ExportWithholdingCertificationQuery(null));

        Assert.Equal(["year"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Validate_RejectsAYearOutsideTheRange(int year)
    {
        var result = await new ExportWithholdingCertificationQueryValidator().ValidateAsync(new ExportWithholdingCertificationQuery(year));

        Assert.Equal(["year"], result.Errors.Select(e => e.PropertyName));
    }
}
