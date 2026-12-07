// <copyright file="CreateIntragroupDividendCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="CreateIntragroupDividendCommand"/>.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="dividends">The dividend repository.</param>
public sealed class CreateIntragroupDividendCommandHandler(ConsolidationGroupStore groups, IRepository<IntragroupDividend> dividends)
    : IRequestHandler<CreateIntragroupDividendCommand, IntragroupDividendDto>
{
    /// <inheritdoc/>
    public Task<IntragroupDividendDto> Handle(CreateIntragroupDividendCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntragroupDividendDto> HandleCoreAsync(CreateIntragroupDividendCommand command, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        var dividend = new IntragroupDividend(
            group.Id,
            command.PayerTenantId!.Value,
            command.ReceiverTenantId!.Value,
            command.DividendDate!.Value,
            command.Amount!.Value,
            command.IncomeAccountId!.Value,
            command.EquityAccountId!.Value);
        await dividends.AddAsync(dividend, cancellationToken).ConfigureAwait(false);
        return IntragroupDividendDto.From(dividend);
    }
}
