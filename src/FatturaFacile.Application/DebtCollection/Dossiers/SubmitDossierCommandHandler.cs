// <copyright file="SubmitDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Handles <see cref="SubmitDossierCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="reader">The dossier reader.</param>
/// <param name="files">The dossier files.</param>
/// <param name="channel">The channel to the enforcement office.</param>
/// <param name="history">The history.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitDossierCommandHandler(
    IRepository<DunningDossier> dossiers,
    DunningDossierReader reader,
    DossierFiles files,
    IEnforcementSubmissionChannel channel,
    DunningHistory history,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitDossierCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(SubmitDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(SubmitDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(dossier.Status, DunningDossierStatuses.Generated, StringComparison.Ordinal))
        {
            throw DebtLegalErrors.DossierNotSubmittable();
        }

        var pdf = await files.PdfAsync(dossier, cancellationToken).ConfigureAwait(false);
        var bundle = await files.BundleAsync(dossier, cancellationToken).ConfigureAwait(false);
        var office = DunningJson.Read<DossierOfficeSnapshot>(dossier.OfficeSnapshot);
        var submission = new EnforcementSubmission(dossier.Id, dossier.Number, office, dossier.Locale, pdf.Content, bundle.Content);
        var outcome = await channel.SubmitAsync(submission, cancellationToken).ConfigureAwait(false);
        if (!outcome.Accepted)
        {
            throw DebtLegalErrors.SubmissionFailed(outcome.Error ?? string.Empty);
        }

        dossier.Status = DunningDossierStatuses.Submitted;
        dossier.SubmittedAt = clock.UtcNow;
        dossier.SubmissionReference = outcome.Reference;
        dossiers.Update(dossier);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = dossier.Number, ["reference"] = outcome.Reference };
        await history
            .RecordAsync(new DunningHistoryEntry(dossier.CustomerId, "dossier_submitted", "dossier", dossier.Id, Level: 3, dossier.Total, dossier.Currency, details), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
