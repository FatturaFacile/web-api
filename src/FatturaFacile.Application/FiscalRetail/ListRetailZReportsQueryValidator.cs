// <copyright file="ListRetailZReportsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of the Z report filters.</summary>
public sealed class ListRetailZReportsQueryValidator : AbstractValidator<ListRetailZReportsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRetailZReportsQueryValidator"/> class.</summary>
    public ListRetailZReportsQueryValidator()
    {
        _ = RuleFor(q => q.From).Must(IsDay).OverridePropertyName("from");
        _ = RuleFor(q => q.To).Must(IsDay).OverridePropertyName("to");
    }

    private static bool IsDay(string? value) =>
        value is null || DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
