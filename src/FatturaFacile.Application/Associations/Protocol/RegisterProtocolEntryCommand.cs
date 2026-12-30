// <copyright file="RegisterProtocolEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Registers incoming, outgoing or internal correspondence with the next number of the year.</summary>
/// <param name="Direction">Incoming, outgoing or internal.</param>
/// <param name="RegisteredOn">The day of registration (yyyy-MM-dd), today when omitted.</param>
/// <param name="DocumentDate">The date of the document (yyyy-MM-dd).</param>
/// <param name="Correspondent">The sender or recipient.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Category">The category.</param>
/// <param name="MeetingId">The related meeting.</param>
/// <param name="FileName">The name of the attached file.</param>
/// <param name="ContentType">The MIME type of the attached file.</param>
/// <param name="Content">The attached file.</param>
public sealed record RegisterProtocolEntryCommand(
    string? Direction,
    string? RegisteredOn,
    string? DocumentDate,
    string? Correspondent,
    string? Subject,
    string? Category,
    string? MeetingId,
    string? FileName,
    string? ContentType,
    ReadOnlyMemory<byte>? Content) : IRequest<ProtocolEntryDto>;
