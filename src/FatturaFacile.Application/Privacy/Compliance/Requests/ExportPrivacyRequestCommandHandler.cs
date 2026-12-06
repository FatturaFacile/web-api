// <copyright file="ExportPrivacyRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="ExportPrivacyRequestCommand"/> (Laravel "DataSubjectRequestWorkflow::export"): only access and
/// portability requests in progress, so after the identity check, produce an export; the delivery is logged and recorded in the
/// history of the request.
/// </summary>
/// <param name="requests">The request operator.</param>
/// <param name="dossiers">The dossier builder.</param>
/// <param name="events">The request history.</param>
/// <param name="logger">The sensitive access logger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ExportPrivacyRequestCommandHandler(
    PrivacyRequestOperator requests,
    PrivacyDossierBuilder dossiers,
    PrivacyRequestEvents events,
    SensitiveAccessLogger logger,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser)
    : IRequestHandler<ExportPrivacyRequestCommand, PrivacyExportFile>
{
    /// <inheritdoc/>
    public Task<PrivacyExportFile> Handle(ExportPrivacyRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyExportFile> HandleCoreAsync(ExportPrivacyRequestCommand command, CancellationToken cancellationToken)
    {
        var found = await requests.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!PrivacyRequestTypes.ProducesExport(found.RequestType))
        {
            throw RequestValidationException.ForField(PrivacyRequestOperator.StatusField, "Only access and portability requests produce an export.");
        }

        if (!string.Equals(found.Status, PrivacyRequestStatuses.InProgress, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(PrivacyRequestOperator.StatusField, "The export is available while the request is in progress, after the identity check.");
        }

        var dossier = await dossiers.BuildAsync(found.SubjectType, found.SubjectId, cancellationToken).ConfigureAwait(false);
        var content = DataSubjectExportArchive.Create(dossier);
        var subjectId = found.SubjectId.ToString();
        await logger.RecordAsync(found.SubjectType, subjectId, "full_subject_export", SensitiveAccessLogger.PortabilityExportAction, command.IpAddress, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync("subject", found.Id.ToString(), SensitiveAccessLogger.ExportCategory, SensitiveAccessLogger.ExportAction, command.IpAddress, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(found, PrivacyRequestEvents.Exported, found.Status, found.Status, currentUser.UserId, "Export zip (JSON and CSV) produced.", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PrivacyExportFile($"data-subject-export-{found.Id}.zip", DataSubjectExportArchive.ContentType, content);
    }
}
