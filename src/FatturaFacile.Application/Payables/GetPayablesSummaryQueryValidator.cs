// <copyright file="GetPayablesSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the query string of the items summary, which takes the rules of the aging request.
/// </summary>
public sealed class GetPayablesSummaryQueryValidator : PayablesAgingFilterValidator<GetPayablesSummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetPayablesSummaryQueryValidator"/> class.
    /// </summary>
    public GetPayablesSummaryQueryValidator()
        : base(q => q.Filter)
    {
    }
}
