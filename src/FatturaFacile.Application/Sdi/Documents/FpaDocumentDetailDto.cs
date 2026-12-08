// <copyright file="FpaDocumentDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// An envelope with its SDI timeline.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="InvoiceId">The sales invoice.</param>
/// <param name="ParentFpaDocumentId">The rejected envelope this one corrects.</param>
/// <param name="Direction">"outbound" or "inbound".</param>
/// <param name="FormatTransmission">The transmission format.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="DocumentNumber">The number.</param>
/// <param name="DocumentDate">The date.</param>
/// <param name="SdiIdentifier">The identifier SDI assigned.</param>
/// <param name="FileName">The file name.</param>
/// <param name="TransmissionProgressive">The ProgressivoInvio.</param>
/// <param name="Status">The status.</param>
/// <param name="ValidationErrors">The validation or rejection errors.</param>
/// <param name="TransmittedAt">When the file was transmitted.</param>
/// <param name="RejectedAt">When SDI rejected it.</param>
/// <param name="ResubmissionDeadlineAt">The end of the resubmission window.</param>
/// <param name="Notifications">The receipts, oldest first.</param>
public sealed record FpaDocumentDetailDto(
    Guid Id,
    Guid? InvoiceId,
    Guid? ParentFpaDocumentId,
    string Direction,
    string FormatTransmission,
    string DocumentType,
    string? DocumentNumber,
    DateOnly? DocumentDate,
    string? SdiIdentifier,
    string? FileName,
    string? TransmissionProgressive,
    string Status,
    JsonElement? ValidationErrors,
    DateTime? TransmittedAt,
    DateTime? RejectedAt,
    DateTime? ResubmissionDeadlineAt,
    IReadOnlyList<FpaNotificationDto> Notifications);
