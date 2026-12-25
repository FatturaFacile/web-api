// <copyright file="ListStatutoryDossiersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="ListStatutoryDossiersQuery"/>.</summary>
public sealed class ListStatutoryDossiersQueryValidator : AbstractValidator<ListStatutoryDossiersQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListStatutoryDossiersQueryValidator"/> class.</summary>
    public ListStatutoryDossiersQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(v => v is null || StatutoryVocabulary.Statuses.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("status")
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(q => q.Standard)
            .Must(v => v is null || StatutoryVocabulary.Standards.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("standard")
            .WithMessage("The selected standard is invalid.");
        _ = RuleFor(q => q.FiscalYearId)
            .Must(v => v is null || Guid.TryParse(v, out _))
            .OverridePropertyName("fiscal_year_id")
            .WithMessage("The fiscal year id field must be a valid UUID.");
        _ = RuleFor(q => q.PerPage)
            .Must(v => v is null || (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) && size is >= 1 and <= 100))
            .OverridePropertyName("per_page")
            .WithMessage("The per page field must be between 1 and 100.");
    }
}
