// <copyright file="ObligationTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// What a performance obligation is made of: a line of an invoice or credit note, its amount and service period, the accounts the
/// recognition moves it between and the document it comes from.
/// </summary>
/// <param name="Description">The description, cut to 255 characters.</param>
/// <param name="Amount">The net amount of the line, negative for a credit.</param>
/// <param name="RecognitionMethod">The recognition method, see <see cref="PerformanceObligation.OverTime"/> and <see cref="PerformanceObligation.PointInTime"/>.</param>
/// <param name="StartDate">The first day of the service.</param>
/// <param name="EndDate">The last day of the service.</param>
/// <param name="RevenueAccountId">The revenue account.</param>
/// <param name="DeferredAccountId">The deferred revenue account.</param>
/// <param name="InvoiceScheduleId">The billed period that carries it.</param>
/// <param name="SourceDocumentType">The kind of document, "invoice" or "credit_note".</param>
/// <param name="SourceDocumentId">The document.</param>
public sealed record ObligationTerms(
    string Description,
    decimal Amount,
    string RecognitionMethod,
    DateOnly StartDate,
    DateOnly EndDate,
    Guid RevenueAccountId,
    Guid DeferredAccountId,
    Guid? InvoiceScheduleId,
    string SourceDocumentType,
    Guid SourceDocumentId);
