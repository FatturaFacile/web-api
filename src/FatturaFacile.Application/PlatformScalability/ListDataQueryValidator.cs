// <copyright file="ListDataQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Validates the paging parameters.</summary>
public sealed class ListDataQueryValidator : AbstractValidator<ListDataQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDataQueryValidator"/> class.</summary>
    /// <param name="options">The settings.</param>
    public ListDataQueryValidator(IOptions<PlatformScaleOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, options.Value.MaxPageSize);
        _ = RuleFor(q => q.Pagination).Must(v => v is null || string.Equals(v, "offset", StringComparison.Ordinal) || string.Equals(v, "cursor", StringComparison.Ordinal)).WithMessage("The pagination is not supported.");
        _ = RuleFor(q => q.Cursor).Must(v => v is null || Guid.TryParse(v, out _)).WithMessage("The cursor is not valid.");
        _ = RuleFor(q => q.Sort).MaximumLength(60);
        _ = RuleFor(q => q.Direction).Must(v => v is null || string.Equals(v, "asc", StringComparison.Ordinal) || string.Equals(v, "desc", StringComparison.Ordinal)).WithMessage("The direction is not supported.");
        _ = RuleFor(q => q.Filter).SetValidator(new DataFilterValidator());
    }
}
