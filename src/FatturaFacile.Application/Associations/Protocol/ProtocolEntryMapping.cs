// <copyright file="ProtocolEntryMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Presents protocol entries with the protected correspondent revealed.</summary>
public static class ProtocolEntryMapping
{
    /// <summary>Maps an entry.</summary>
    /// <param name="entry">The stored entry.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The data.</returns>
    public static ProtocolEntryDto ToDto(AssociationProtocolEntry entry, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(protector);
        return new ProtocolEntryDto
        {
            Id = entry.Id,
            FiscalYear = entry.FiscalYear,
            SequentialNumber = entry.SequentialNumber,
            Number = entry.Number,
            Direction = entry.Direction,
            RegisteredOn = entry.RegisteredOn,
            DocumentDate = entry.DocumentDate,
            Correspondent = protector.Reveal(entry.CorrespondentProtected),
            Subject = entry.Subject,
            Category = entry.Category,
            MeetingId = entry.MeetingId,
            OriginalName = entry.OriginalName,
            MimeType = entry.MimeType,
            Size = entry.Size,
            CancelledAt = entry.CancelledAt is { } at ? DateTime.SpecifyKind(at, DateTimeKind.Utc) : null,
            CancellationReason = entry.CancellationReason,
        };
    }
}
