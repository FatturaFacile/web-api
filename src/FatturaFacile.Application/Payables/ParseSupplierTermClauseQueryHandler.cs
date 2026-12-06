// <copyright file="ParseSupplierTermClauseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Reads the cash-discount terms of a payment clause (Laravel "SupplierTermService::parse").
/// </summary>
public sealed class ParseSupplierTermClauseQueryHandler : IRequestHandler<ParseSupplierTermClauseQuery, SupplierTermClauseDto>
{
    /// <inheritdoc />
    public Task<SupplierTermClauseDto> Handle(ParseSupplierTermClauseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var terms = SkontoClauseParser.Parse(request.Clause.Value) ?? throw PayableErrors.ClauseUnreadable();
        return Task.FromResult(new SupplierTermClauseDto(PayableAmounts.Text(terms.Percentage), terms.Days, terms.NetDays));
    }
}
