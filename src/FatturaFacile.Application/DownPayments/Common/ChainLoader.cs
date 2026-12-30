// <copyright file="ChainLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Primitives;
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
    public Task<DownPaymentInstallment> InstallmentAsync(DownPaymentChain chain, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);

        // Tracked: the caller changes the installment
        return OfChainAsync(installments, id, found => found.ChainId == chain.Id, DownPaymentErrors.InstallmentNotFound, cancellationToken);
    }

    /// <summary>Loads a deposit of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="id">The deposit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting deposit.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The deposit is not part of the chain.</exception>
    public Task<EarnestAndSecurityDeposit> DepositAsync(DownPaymentChain chain, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);

        // Tracked: the caller changes the deposit
        return OfChainAsync(deposits, id, found => found.ChainId == chain.Id, DownPaymentErrors.DepositNotFound, cancellationToken);
    }

    /// <summary>Loads a link of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="id">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting link.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The link is not part of the chain.</exception>
    public Task<DownPaymentLink> LinkAsync(DownPaymentChain chain, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);

        // Tracked: the caller changes the link
        return OfChainAsync(links, id, found => found.ChainId == chain.Id, DownPaymentErrors.LinkNotFound, cancellationToken);
    }

    private static async Task<T> OfChainAsync<T>(IRepository<T> records, Guid id, Func<T, bool> belongs, Func<Exception> missing, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        var found = await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return found is not null && belongs(found) ? found : throw missing();
    }
}
