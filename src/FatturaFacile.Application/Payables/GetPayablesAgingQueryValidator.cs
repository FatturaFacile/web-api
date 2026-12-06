// <copyright file="GetPayablesAgingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the payables aging.
/// </summary>
public sealed class GetPayablesAgingQueryValidator : PayablesAgingFilterValidator<GetPayablesAgingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetPayablesAgingQueryValidator"/> class.
    /// </summary>
    public GetPayablesAgingQueryValidator()
        : base(q => q.Filter)
    {
    }
}
