// <copyright file="ListOwnAsnsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;
using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="ListOwnAsnsQuery"/>.
/// </summary>
public sealed class ListOwnAsnsQueryValidator : AbstractValidator<ListOwnAsnsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListOwnAsnsQueryValidator"/> class.</summary>
    public ListOwnAsnsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => v is null || SupplierAsnStatuses.All.Contains(v, StringComparer.Ordinal));
    }
}
