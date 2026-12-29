// <copyright file="AddMeetingAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Attaches a document to the notice.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The MIME type.</param>
/// <param name="Content">The content.</param>
public sealed record AddMeetingAttachmentCommand(Guid MeetingId, string? FileName, string? ContentType, ReadOnlyMemory<byte>? Content)
    : IRequest<MeetingAttachmentDto>;
