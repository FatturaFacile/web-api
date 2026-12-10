// <copyright file="ClmCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Finds the CLM rows of the active company.
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="templates">The clause templates.</param>
/// <param name="links">The linked records.</param>
public sealed class ClmCatalogue(
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmClauseTemplate> templates,
    IRepository<ClmLinkedRecord> links)
{
    /// <summary>Gets a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked contract.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist in the company.</exception>
    public async Task<ClmContractAgreement> RequireContractAsync(Guid id, CancellationToken cancellationToken) =>
        await contracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.ContractNotFound();

    /// <summary>Gets a clause template (a company one or a global one).</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked template.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The template does not exist.</exception>
    public async Task<ClmClauseTemplate> RequireTemplateAsync(Guid id, CancellationToken cancellationToken) =>
        await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.TemplateNotFound();

    /// <summary>Gets a linked record of a contract.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="linkId">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked link.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract has no such link.</exception>
    public async Task<ClmLinkedRecord> RequireLinkAsync(Guid contractId, Guid linkId, CancellationToken cancellationToken)
    {
        var link = await links.GetByIdAsync(linkId, cancellationToken).ConfigureAwait(false);
        return link is not null && link.ContractId == contractId ? link : throw ClmErrors.LinkNotFound();
    }
}
