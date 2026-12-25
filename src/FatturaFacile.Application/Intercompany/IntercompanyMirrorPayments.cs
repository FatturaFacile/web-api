// <copyright file="IntercompanyMirrorPayments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Writes the paid amount on a mirror, in the books of the receiving entity.
/// </summary>
/// <param name="passives">The supplier documents.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyMirrorPayments(IRepository<PassiveInvoice> passives, MemberTenantScope tenantScope, IUnitOfWork unitOfWork)
{
    /// <summary>Sets what was paid on a mirror and saves it.</summary>
    /// <param name="mirrorTenantId">The receiving entity.</param>
    /// <param name="documentId">The mirror.</param>
    /// <param name="paid">The paid amount.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the mirror is saved.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">When the mirror is gone.</exception>
    public Task ApplyAsync(Guid mirrorTenantId, Guid documentId, decimal paid, CancellationToken cancellationToken) =>
        tenantScope.RunAsAsync(mirrorTenantId, async () =>
        {
            var passive = await passives.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.MirrorNotAvailable();
            passive.ApplyPaid(Math.Round(paid, 2, MidpointRounding.AwayFromZero));
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        });
}
