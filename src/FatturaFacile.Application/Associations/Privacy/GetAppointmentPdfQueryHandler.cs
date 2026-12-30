// <copyright file="GetAppointmentPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="GetAppointmentPdfQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="subjects">The appointed subjects.</param>
/// <param name="documents">The documents.</param>
public sealed class GetAppointmentPdfQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationPrivacySubject> subjects,
    PrivacyDocuments documents)
    : IRequestHandler<GetAppointmentPdfQuery, AssociationFileDto>
{
    private static readonly string[] Appointable = ["processor", "dpo", "authorized"];

    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetAppointmentPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetAppointmentPdfQuery request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var subject = await subjects.GetByIdAsync(request.SubjectId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Subject not found.");
        if (!Appointable.Contains(subject.Role, StringComparer.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_privacy.no_appointment_for_role", "No letter of appointment exists for this role.");
        }

        var letter = await documents.AppointmentAsync(subject, cancellationToken).ConfigureAwait(false);
        return PrivacyDocumentPdf.Render(letter, "appointment.pdf");
    }
}
