// <copyright file="ExportAuditTrailQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportAuditTrailQueryValidatorTests
{
    private readonly ExportAuditTrailQueryValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("csv")]
    [InlineData("json")]
    public void Validate_AcceptsTheFormats(string? format) =>
        Assert.True(_validator.Validate(Valid() with { Format = format }).IsValid);

    [Fact]
    public void Validate_RequiresTheRange()
    {
        var errors = _validator.Validate(new ExportAuditTrailQuery()).Errors;

        Assert.Equal(["from", "to"], errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(errors, e => string.Equals(e.ErrorMessage, "The to field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TheEndMustNotPrecedeTheStart()
    {
        var error = Assert.Single(_validator.Validate(Valid() with { To = new DateOnly(2025, 1, 1) }).Errors);

        Assert.Equal(("to", "The to field must be a date after or equal to from."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public void Validate_RejectsAnUnknownFormat()
    {
        var error = Assert.Single(_validator.Validate(Valid() with { Format = "xlsx" }).Errors);

        Assert.Equal(("format", "The selected format is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    private static ExportAuditTrailQuery Valid() => new() { From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 12, 31) };
}
