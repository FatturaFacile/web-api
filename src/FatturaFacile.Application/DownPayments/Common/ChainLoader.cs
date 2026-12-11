// <copyright file="ChainLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Loads a chain and the records that belong to it, refusing (404) what does not exist in the active company or in the chain.
/// </summary>
/// <param name="chains">The chains.</param>
/// <param name="installments">The installments.</param>
/// <param name="deposits">The deposits.</param>
/// <param name="links">The links.</param>
public sealed class ChainLoader(
    IRepository<DownPaymentChain> chains,
    IRepository<DownPaymentInstallment> installments,
    IRepository<EarnestAndSecurityDeposit> deposits,
    IRepository<DownPaymentLink> links)
{
    /// <summary>Loads a chain.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting chain.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The chain does not exist.</exception>
    public async Task<DownPaymentChain> ChainAsync(Guid id, CancellationToken cancellationToken) =>
        await chains.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DownPaymentErrors.ChainNotFound();

    /// <summary>Loads an installment of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="id">The installment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting installment.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The installment is not part of the chain.</exception>
    public async Task<DownPaymentInstallment> InstallmentAsync(DownPaymentChain chain, Guid id, CancellationToken cancellationToken)
    {
        return (await installments.ListAsync(i => i.Id == id && i.ChainId == chain.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DownPaymentErrors.InstallmentNotFound();
    }

    /// <summary>Loads a deposit of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="id">The deposit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting deposit.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The deposit is not part of the chain.</exception>
    public async Task<EarnestAndSecurityDeposit> DepositAsync(DownPaymentChain chain, Guid id, CancellationToken cancellationToken)
    {
        return (await deposits.ListAsync(d => d.Id == id && d.ChainId == chain.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DownPaymentErrors.DepositNotFound();
    }

    /// <summary>Loads a link of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="id">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting link.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The link is not part of the chain.</exception>
    public async Task<DownPaymentLink> LinkAsync(DownPaymentChain chain, Guid id, CancellationToken cancellationToken)
    {
        return (await links.ListAsync(l => l.Id == id && l.ChainId == chain.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DownPaymentErrors.LinkNotFound();
    }
}
