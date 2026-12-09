// <copyright file="GetLedgerEntryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Handles <see cref="GetLedgerEntryQuery"/>.
/// </summary>
/// <param name="reader">The ledger reader.</param>
public sealed class GetLedgerEntryQueryHandler(LedgerReader reader) : IRequestHandler<GetLedgerEntryQuery, CommissionEntryDto>
{
    /// <inheritdoc/>
    public Task<CommissionEntryDto> Handle(GetLedgerEntryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.ShowAsync(request.Id, cancellationToken);
    }
}
