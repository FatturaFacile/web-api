// <copyright file="GetLedgerAgingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the ledger aging: the rules of the Laravel "PayablesAgingRequest".
/// </summary>
public sealed class GetLedgerAgingQueryValidator : PayablesAgingFilterValidator<GetLedgerAgingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetLedgerAgingQueryValidator"/> class.
    /// </summary>
    public GetLedgerAgingQueryValidator()
        : base(q => q.Filter)
    {
    }
}
