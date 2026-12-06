// <copyright file="AccountingTemplateJournalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// The journal a template yields, ready to be posted by the journal of the general ledger.
/// </summary>
/// <param name="Template">The template.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="FiscalPeriodId">The fiscal period, or <see langword="null"/> to use the period of the posting date.</param>
/// <param name="Description">The journal description.</param>
/// <param name="Status">The journal status (draft or posted).</param>
/// <param name="PostToLedgers">The ledger books the journal is also posted to.</param>
/// <param name="Lines">The balanced journal lines.</param>
public sealed record AccountingTemplateJournalRequest(
    AccountingTemplate Template,
    DateOnly PostingDate,
    Guid? FiscalPeriodId,
    string Description,
    string Status,
    IReadOnlyList<string> PostToLedgers,
    IReadOnlyList<AccountingTemplatePreviewLineDto> Lines);
