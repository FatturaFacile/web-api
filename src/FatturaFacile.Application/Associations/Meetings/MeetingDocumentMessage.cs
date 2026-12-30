// <copyright file="MeetingDocumentMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Communication;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>A document of a meeting to send to people.</summary>
/// <param name="SubjectType">What is delivered.</param>
/// <param name="SubjectId">The delivered record.</param>
/// <param name="LogDocumentType">The document type of the shared delivery log.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text.</param>
/// <param name="Attachment">The e-mail attachment for a person, by name.</param>
public sealed record MeetingDocumentMessage(
    string SubjectType,
    Guid SubjectId,
    string LogDocumentType,
    string Subject,
    string Body,
    Func<string, TransportAttachment> Attachment);
