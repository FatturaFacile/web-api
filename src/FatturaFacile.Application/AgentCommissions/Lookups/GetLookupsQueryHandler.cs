// <copyright file="GetLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Lookups;

/// <summary>
/// Handles <see cref="GetLookupsQuery"/>.
/// </summary>
public sealed class GetLookupsQueryHandler : IRequestHandler<GetLookupsQuery, LookupsDto>
{
    /// <inheritdoc/>
    public Task<LookupsDto> Handle(GetLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new LookupsDto(
            AgentTypes.All,
            FiscalRegimes.All,
            EnasarcoMandates.All,
            AccrualBases.All,
            RateTypes.All,
            SplitModes.All,
            SettlementChannels.All,
            PeriodTypes.All,
            StatementStatuses.All,
            EntryStatuses.All));
    }
}
