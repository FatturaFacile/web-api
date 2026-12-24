// <copyright file="CustomsDossierStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Finds the dossiers of the company, their charges and their assessment decisions.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="charges">The charges.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="assessments">The assessment decisions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsDossierStore(
    IRepository<CustomsDossier> dossiers,
    IRepository<CustomsDossierCharge> charges,
    IRepository<CustomsDeclaration> declarations,
    ICustomsAssessmentReader assessments,
    IMapper mapper)
{
    /// <summary>Gets a tracked dossier.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The dossier does not exist in the company.</exception>
    public async Task<CustomsDossier> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await dossiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.DossierNotFound();

    /// <summary>Lists the charges of a dossier.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The charges, oldest first.</returns>
    public async Task<IReadOnlyList<CustomsDossierCharge>> ChargesAsync(Guid dossierId, CancellationToken cancellationToken)
    {
        var found = await charges.ListAsync(c => c.DossierId == dossierId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)];
    }

    /// <summary>Lists the import assessment decisions of the declarations of a dossier, every version.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decisions.</returns>
    public async Task<IReadOnlyList<CustomsAssessmentSummaryDto>> AssessmentsAsync(Guid dossierId, CancellationToken cancellationToken)
    {
        var linked = await declarations.ListAsync(d => d.DossierId == dossierId, cancellationToken).ConfigureAwait(false);
        var ids = linked.Select(d => d.Id).ToHashSet();
        if (ids.Count == 0)
        {
            return [];
        }

        var all = await assessments.ListAsync(cancellationToken).ConfigureAwait(false);
        return [.. all.Where(a => ids.Contains(a.DeclarationId) && !string.Equals(a.DocumentType, ICustomsAssessmentReader.ExportDocumentType, StringComparison.Ordinal))];
    }

    /// <summary>Presents a dossier without its related rows.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <returns>The presentation.</returns>
    public CustomsDossierDto Present(CustomsDossier dossier) => mapper.Map<CustomsDossierDto>(dossier);

    /// <summary>Presents a charge.</summary>
    /// <param name="charge">The charge.</param>
    /// <returns>The presentation.</returns>
    public CustomsDossierChargeDto Present(CustomsDossierCharge charge) => mapper.Map<CustomsDossierChargeDto>(charge);
}
