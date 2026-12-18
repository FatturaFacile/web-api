// <copyright file="BillingBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Reads the billing contract of a project and what depends on it: the guarantee retention and the advance recouped.</summary>
/// <param name="contracts">The billing contracts.</param>
/// <param name="certificates">The SAL certificates.</param>
/// <param name="retention">The retention ledger.</param>
public sealed class BillingBook(
    IRepository<PrjBillingContract> contracts,
    IRepository<PrjSalCertificate> certificates,
    IRepository<PrjRetentionLedgerEntry> retention)
{
    /// <summary>Refuses to bill a project that is closed or cancelled.</summary>
    /// <param name="project">The project.</param>
    /// <exception cref="ConflictException">The project is closed.</exception>
    public static void EnsureOpen(PrjProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw PrjErrors.ProjectClosed(project.Status);
        }
    }

    /// <summary>Refuses to bill when the project is closed, the contract is not active or its model does not allow the billing.</summary>
    /// <param name="project">The project.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="allowed">Tells whether the model allows the kind of billing.</param>
    /// <exception cref="ConflictException">The billing is refused.</exception>
    public static void EnsureBillable(PrjProject project, PrjBillingContract contract, Func<string, bool> allowed)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(allowed);
        EnsureOpen(project);
        if (!contract.IsBillable)
        {
            throw BillingErrors.ContractNotBillable();
        }

        if (!allowed(contract.BillingModel))
        {
            throw BillingErrors.ModelNotAllowed(contract.BillingModel);
        }
    }

    /// <summary>Finds the contract of a project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract, or <see langword="null"/> when the project has none.</returns>
    public async Task<PrjBillingContract?> FindAsync(Guid projectId, CancellationToken cancellationToken) =>
        (await contracts.ListAsync(c => c.ProjectId == projectId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Gets the contract of a project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract.</returns>
    /// <exception cref="EntityNotFoundException">The project has no contract.</exception>
    public async Task<PrjBillingContract> RequireAsync(Guid projectId, CancellationToken cancellationToken) =>
        await FindAsync(projectId, cancellationToken).ConfigureAwait(false) ?? throw BillingErrors.ContractNotFound();

    /// <summary>Gets the guarantee retention of a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amounts withheld, released and held.</returns>
    public Task<RetentionBalanceDto> BalanceAsync(PrjBillingContract contract, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return BalanceCoreAsync(contract, cancellationToken);
    }

    /// <summary>Gets the advance already recouped by the live certificates of a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The advance recouped.</returns>
    public Task<decimal> AdvanceRecoupedAsync(PrjBillingContract contract, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return AdvanceRecoupedCoreAsync(contract, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<RetentionBalanceDto> BalanceCoreAsync(PrjBillingContract contract, CancellationToken cancellationToken)
    {
        var entries = await retention.ListAsync(e => e.BillingContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var withheld = entries.Where(e => string.Equals(e.EntryType, PrjBillingVocabulary.RetentionWithheld, StringComparison.Ordinal)).Sum(e => e.Amount);
        var released = entries.Where(e => string.Equals(e.EntryType, PrjBillingVocabulary.RetentionReleased, StringComparison.Ordinal)).Sum(e => e.Amount);
        return new RetentionBalanceDto
        {
            Withheld = Round(withheld),
            Released = Round(released),
            Balance = Round(withheld - released),
            ReleaseRule = contract.RetentionReleaseRule,
            ReleaseDate = contract.RetentionReleaseDate,
        };
    }

    private async Task<decimal> AdvanceRecoupedCoreAsync(PrjBillingContract contract, CancellationToken cancellationToken)
    {
        var live = await certificates.ListAsync(s => s.BillingContractId == contract.Id && s.Status != PrjBillingVocabulary.SalCancelled, cancellationToken).ConfigureAwait(false);
        return Round(live.Sum(s => s.AdvanceDeductionAmount));
    }
}
