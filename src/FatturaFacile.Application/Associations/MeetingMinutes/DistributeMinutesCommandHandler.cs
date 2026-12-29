// <copyright file="DistributeMinutesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Handles <see cref="DistributeMinutesCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="roster">The participants.</param>
/// <param name="sender">The delivery.</param>
/// <param name="texts">The localized texts.</param>
/// <param name="document">The layout.</param>
public sealed class DistributeMinutesCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMinutes> minutes,
    MeetingRoster roster,
    MeetingDocumentSender sender,
    MeetingTexts texts,
    MinutesDocument document)
    : IRequestHandler<DistributeMinutesCommand, IReadOnlyList<MeetingDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MeetingDeliveryDto>> Handle(DistributeMinutesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MeetingDeliveryDto>> HandleCoreAsync(DistributeMinutesCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var found = await MinutesRules.RequireAsync(minutes, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(found.Status, MinutesRules.Approved, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.minutes_not_approved", "The minutes are not approved yet.");
        }

        var participants = await roster.ReadAsync(found.MeetingId, cancellationToken).ConfigureAwait(false);
        var people = await sender.SelectAsync(found.Id, participants, request.Mode!, request.MemberIds, cancellationToken).ConfigureAwait(false);
        var line = await texts.TextAsync("minutes_mail_line", $"Please find attached the minutes \"{found.Title}\".", cancellationToken, ("title", found.Title)).ConfigureAwait(false);
        var pdf = await document.RenderAsync(found, cancellationToken).ConfigureAwait(false);
        var message = new MeetingDocumentMessage(
            AssociationDelivery.MinutesSubject,
            found.Id,
            "assoc_minutes",
            found.Title,
            line,
            _ => new TransportAttachment("minutes.pdf", "application/pdf", pdf));
        return await sender.SendAsync(message, people, request.Channel!, cancellationToken).ConfigureAwait(false);
    }
}
