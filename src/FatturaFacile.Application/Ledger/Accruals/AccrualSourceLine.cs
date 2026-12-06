// <copyright file="AccrualSourceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// A line of a document that carries competence dates, and so may need an accrual or a deferral at a cut-off.
/// </summary>
/// <param name="SourceType">The kind of line (see <see cref="Domain.Ledger.AccrualSourceTypes"/>).</param>
/// <param name="SourceDocumentType">The type of the document the line belongs to.</param>
/// <param name="SourceDocumentId">The document.</param>
/// <param name="SourceLineId">The line.</param>
/// <param name="SourceDocumentNumber">The number of the document.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="Description">The description of the line.</param>
/// <param name="Amount">The net amount of the line in the accounting currency.</param>
/// <param name="CompetenceStart">The first day of the competence.</param>
/// <param name="CompetenceEnd">The last day of the competence.</param>
/// <param name="Direction">The direction: "cost" or "revenue".</param>
/// <param name="AccountId">The income statement account of the line, when it has one.</param>
/// <param name="CostCenterId">The cost center of the line, when it has one.</param>
public sealed record AccrualSourceLine(
    string SourceType,
    string SourceDocumentType,
    Guid SourceDocumentId,
    Guid SourceLineId,
    string? SourceDocumentNumber,
    DateOnly DocumentDate,
    string Description,
    decimal Amount,
    DateOnly CompetenceStart,
    DateOnly CompetenceEnd,
    string Direction,
    Guid? AccountId,
    Guid? CostCenterId);
