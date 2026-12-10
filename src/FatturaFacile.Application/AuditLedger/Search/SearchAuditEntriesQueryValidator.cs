// <copyright file="SearchAuditEntriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AuditLedger.Common;
using FluentValidation;

namespace FatturaFacile.Application.AuditLedger.Search;

/// <summary>
/// Validates <see cref="SearchAuditEntriesQuery"/> (the rules of the Laravel "SearchAuditEntriesRequest": optional days, a window of
/// at most 366 days, a short cursor, a page size of 1 to 200 and the filters).
/// </summary>
public sealed class SearchAuditEntriesQueryValidator : AuditFilterValidator<SearchAuditEntriesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SearchAuditEntriesQueryValidator"/> class.
    /// </summary>
    public SearchAuditEntriesQueryValidator()
    {
        AddFilterRules(q => q.Filters, windowRequired: false);
        _ = RuleFor(q => q.Cursor)
            .MaximumLength(100)
            .WithMessage("The cursor field must not be greater than 100 characters.")
            .OverridePropertyName("cursor");
        _ = RuleFor(q => q.Limit)
            .Must(text => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out _))
            .WithMessage("The limit field must be an integer.")
            .Must(text => !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value >= 1)
            .WithMessage("The limit field must be at least 1.")
            .Must(text => !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value <= AuditCursor.MaxLimit)
            .WithMessage($"The limit field must not be greater than {AuditCursor.MaxLimit}.")
            .When(q => !string.IsNullOrWhiteSpace(q.Limit))
            .OverridePropertyName("limit");
    }
}
