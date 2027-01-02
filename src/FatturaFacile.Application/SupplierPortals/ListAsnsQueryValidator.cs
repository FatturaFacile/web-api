// <copyright file="ListAsnsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;
using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="ListAsnsQuery"/>.
/// </summary>
public sealed class ListAsnsQueryValidator : AbstractValidator<ListAsnsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListAsnsQueryValidator"/> class.</summary>
    public ListAsnsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => v is null || (!string.Equals(v, SupplierAsnStatuses.Draft, StringComparison.Ordinal) && SupplierAsnStatuses.All.Contains(v, StringComparer.Ordinal)));
        _ = RuleFor(q => q.Ddt).MaximumLength(60);
        _ = RuleFor(q => q.Sscc).MaximumLength(30);
    }
}
