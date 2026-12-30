// <copyright file="CancelChainCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="CancelChainCommand"/> (Laravel "ChainService::cancel"): a chain that issued a document or a deposit stays, and a
/// cancelled chain is not cancelled again.
/// </summary>
/// <param name="loader">The loader of the chain.</param>
/// <param name="links">The links.</param>
/// <param name="deposits">The deposits.</param>
/// <param name="installments">The installments.</param>
/// <param name="reader">The reader of the graph.</param>
/// <param name="ledger">The ledger of the chain.</param>
public sealed class CancelChainCommandHandler(
    ChainLoader loader,
    IRepository<DownPaymentLink> links,
    IRepository<EarnestAndSecurityDeposit> deposits,
    IRepository<DownPaymentInstallment> installments,
    ChainReader reader,
    ChainLedger ledger)
    : IRequestHandler<CancelChainCommand, ChainDetailDto>
{
    /// <inheritdoc/>
    public Task<ChainDetailDto> Handle(CancelChainCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChainDetailDto> HandleCoreAsync(CancelChainCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(chain.Status, ChainStatuses.Cancelled, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.ChainClosed();
        }

        if (await links.AnyAsync(l => l.ChainId == chain.Id, cancellationToken).ConfigureAwait(false)
            || await deposits.AnyAsync(d => d.ChainId == chain.Id, cancellationToken).ConfigureAwait(false))
        {
            throw DownPaymentErrors.ChainHasDocuments();
        }

        chain.Cancel();
        foreach (var installment in await installments.ListAsync(i => i.ChainId == chain.Id, cancellationToken).ConfigureAwait(false))
        {
            installment.ChangeStatus(InstallmentStatuses.Cancelled);
            installments.Update(installment);
        }

        await ledger.FlushAsync(cancellationToken).ConfigureAwait(false);

        return await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false);
    }
}
