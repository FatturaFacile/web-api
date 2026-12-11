// <copyright file="ResolveDepositCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Handles <see cref="ResolveDepositCommand"/> (Laravel "DepositService::resolve").
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="deposits">The deposits.</param>
/// <param name="reader">The reader of the graph.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ResolveDepositCommandHandler(ChainLoader loader, DepositService deposits, ChainReader reader, ITenantCalendar calendar)
    : IRequestHandler<ResolveDepositCommand, ChainDetailDto>
{
    /// <inheritdoc/>
    public Task<ChainDetailDto> Handle(ResolveDepositCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChainDetailDto> HandleCoreAsync(ResolveDepositCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        var deposit = await loader.DepositAsync(chain, command.DepositId, cancellationToken).ConfigureAwait(false);
        var date = command.Date.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var doubled = string.Equals(command.RefundMode.Value ?? "single", "double", StringComparison.Ordinal);
        _ = await deposits.ResolveAsync(chain, deposit, new DepositResolutionRequest(command.Resolution.Value!, date, doubled, command.PaymentAccount.Value, command.Notes.Value), cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false);
    }
}
