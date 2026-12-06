// <copyright file="ExportSubjectDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="ExportSubjectDossierCommand"/> (Laravel "GlobalPrivacyComplianceService::exportSubjectDossier"): the
/// dossier contains personal data, so the export is written to the sensitive access log with the user and the IP address.
/// </summary>
/// <param name="dossiers">The dossier builder.</param>
/// <param name="logger">The sensitive access logger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportSubjectDossierCommandHandler(PrivacyDossierBuilder dossiers, SensitiveAccessLogger logger, IUnitOfWork unitOfWork)
    : IRequestHandler<ExportSubjectDossierCommand, SubjectDossierDto>
{
    /// <inheritdoc/>
    public Task<SubjectDossierDto> Handle(ExportSubjectDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubjectDossierDto> HandleCoreAsync(ExportSubjectDossierCommand command, CancellationToken cancellationToken)
    {
        if (!PrivacySubjectTypes.Portable.Contains(command.SubjectType, StringComparer.Ordinal))
        {
            throw new RequestValidationException("unsupported_subject_type", "Unsupported subject type.", parameters: null);
        }

        var dossier = await dossiers.BuildAsync(command.SubjectType, command.SubjectId, cancellationToken).ConfigureAwait(false);
        var subjectId = command.SubjectId.ToString();
        await logger.RecordAsync(command.SubjectType, subjectId, "full_subject_dossier", SensitiveAccessLogger.PortabilityExportAction, command.IpAddress, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(command.SubjectType, subjectId, SensitiveAccessLogger.ExportCategory, SensitiveAccessLogger.PortabilityExportAction, command.IpAddress, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return dossier;
    }
}
