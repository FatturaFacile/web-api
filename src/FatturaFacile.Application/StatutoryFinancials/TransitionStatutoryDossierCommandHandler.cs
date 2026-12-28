// <copyright file="TransitionStatutoryDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="TransitionStatutoryDossierCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionStatutoryDossierCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    DossierAccess access,
    DossierViews views,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TransitionStatutoryDossierCommand, DossierSummaryDto>
{
    /// <inheritdoc/>
    public Task<DossierSummaryDto> Handle(TransitionStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Allowed(string from, string to) => from switch
    {
        StatutoryVocabulary.Validated => string.Equals(to, StatutoryVocabulary.Locked, StringComparison.Ordinal),
        StatutoryVocabulary.Locked => string.Equals(to, StatutoryVocabulary.Filed, StringComparison.Ordinal)
            || string.Equals(to, StatutoryVocabulary.Draft, StringComparison.Ordinal),
        _ => false,
    };

    private async Task<DossierSummaryDto> HandleCoreAsync(TransitionStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var target = request.Target!;
        // A validated status without a validation date means the content changed after the XBRL export.
        var unvalidated = string.Equals(dossier.Status, StatutoryVocabulary.Validated, StringComparison.Ordinal) && dossier.ValidatedAt is null;
        if (unvalidated || !Allowed(dossier.Status, target))
        {
            throw StatutoryErrors.TransitionNotAllowed(dossier.Status, target);
        }

        switch (target)
        {
            case StatutoryVocabulary.Filed:
                if (dossier.XbrlArtifactId is null || string.Equals(dossier.ValidationStatus, StatutoryVocabulary.ValidationInvalid, StringComparison.Ordinal))
                {
                    throw StatutoryErrors.FilingRequiresValidXbrl();
                }

                dossier.FiledAt = clock.UtcNow;
                dossier.FilingReference = request.Reference;
                break;
            case StatutoryVocabulary.Locked:
                dossier.LockedAt = clock.UtcNow;
                break;
            default:
                dossier.LockedAt = null;
                DossierValidation.Invalidate(dossier);
                break;
        }

        dossier.Status = target;
        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.SummaryAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
