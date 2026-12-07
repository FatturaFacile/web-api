// <copyright file="GetVatRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Validates <see cref="GetVatRegisterQuery"/> (Laravel "VatRegisterRequest"): both days are required, the last is not before the
/// first, and the format is "json" or "csv".
/// </summary>
public sealed class GetVatRegisterQueryValidator : AbstractValidator<GetVatRegisterQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetVatRegisterQueryValidator"/> class.
    /// </summary>
    public GetVatRegisterQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .NotNull()
            .WithMessage("The to field is required.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To)
            .Must((query, to) => to >= query.From)
            .When(q => q.From is not null && q.To is not null)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.Format)
            .Must(format => string.Equals(format, GetVatRegisterQuery.JsonFormat, StringComparison.Ordinal) || string.Equals(format, GetVatRegisterQuery.CsvFormat, StringComparison.Ordinal))
            .When(q => q.Format is not null)
            .WithMessage("The selected format is invalid.")
            .OverridePropertyName("format");
    }
}
