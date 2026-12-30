// <copyright file="ExportPrivacyNoticePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="ExportPrivacyNoticePdfQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="documents">The documents.</param>
public sealed class ExportPrivacyNoticePdfQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProcessingActivity> activities,
    PrivacyDocuments documents)
    : IRequestHandler<ExportPrivacyNoticePdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(ExportPrivacyNoticePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(ExportPrivacyNoticePdfQuery request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var activity = await ProcessingActivityLookup.RequireAsync(activities, request.ActivityId, cancellationToken).ConfigureAwait(false);
        var notice = await documents.NoticeAsync(activity, cancellationToken).ConfigureAwait(false);
        List<string> lines = [.. MeetingLetters.Wrap(notice.Warning)];
        foreach (var section in notice.Sections)
        {
            lines.Add(string.Empty);
            lines.AddRange(MeetingLetters.Wrap(section.Heading));
            lines.AddRange(section.Text.Split('\n').SelectMany(MeetingLetters.Wrap));
        }

        return new AssociationFileDto(SimplePdfWriter.Write(notice.Title, lines), "application/pdf", "privacy-notice.pdf");
    }
}
