// <copyright file="SalBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Reads the SAL certificates of a project.</summary>
/// <param name="certificates">The SAL certificates.</param>
public sealed class SalBook(IRepository<PrjSalCertificate> certificates)
{
    /// <summary>Gets a certificate of a project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="salId">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The project has no such certificate.</exception>
    public async Task<PrjSalCertificate> RequireAsync(Guid projectId, Guid salId, CancellationToken cancellationToken) =>
        (await certificates.ListAsync(s => s.Id == salId && s.ProjectId == projectId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw BillingErrors.SalNotFound();
}
