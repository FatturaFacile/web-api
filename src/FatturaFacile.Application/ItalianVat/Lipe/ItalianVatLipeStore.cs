// <copyright file="ItalianVatLipeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The operations shared by the LIPE handlers: finding a communication and refreshing its reconciliation.
/// </summary>
/// <param name="communications">The ItalianVatLipeCommunication repository.</param>
/// <param name="settlements">The VatSettlement repository.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ItalianVatLipeStore(
    IRepository<ItalianVatLipeCommunication> communications,
    IRepository<VatSettlement> settlements,
    ItalianVatLipeReconciler reconciler,
    IUnitOfWork unitOfWork)
{
    /// <summary>Finds a communication of the tenant.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The communication does not exist.</exception>
    public async Task<ItalianVatLipeCommunication> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await communications.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ItalianVatRefusals.LipeMissing();

    /// <summary>Re-runs the reconciliation of a communication against the current ledger and saves it.</summary>
    /// <param name="communication">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task RefreshAsync(ItalianVatLipeCommunication communication, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(communication);
        return RefreshCoreAsync(communication, cancellationToken);
    }

    /// <summary>Saves the changes of a communication.</summary>
    /// <param name="communication">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public async Task SaveAsync(ItalianVatLipeCommunication communication, CancellationToken cancellationToken)
    {
        communications.Update(communication);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task RefreshCoreAsync(ItalianVatLipeCommunication communication, CancellationToken cancellationToken)
    {
        var ids = ItalianVatJson.Read<List<Guid>>(communication.SettlementIdsJson);
        var found = await settlements.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var reconciliation = await reconciler.ReconcileAsync([.. found.OrderBy(s => s.PeriodFrom)], cancellationToken).ConfigureAwait(false);
        communication.Reconcile(reconciliation.Status, ItalianVatJson.Write(reconciliation));
        await SaveAsync(communication, cancellationToken).ConfigureAwait(false);
    }
}
