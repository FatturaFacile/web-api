// <copyright file="ReturnEvaluationRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// What the eligibility evaluator needs to know about a return.
/// </summary>
/// <param name="ContactId">The customer.</param>
/// <param name="InvoiceId">The invoice the goods were sold with.</param>
/// <param name="DeliveryNoteId">The delivery note the goods were delivered with.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="RequestedOn">The day of the request (default today).</param>
/// <param name="RestockingFeePercent">The restocking fee percentage asked by the caller (default the one of the settings).</param>
/// <param name="Lines">The lines.</param>
public sealed record ReturnEvaluationRequest(
    Guid ContactId,
    Guid? InvoiceId,
    Guid? DeliveryNoteId,
    string ReasonCode,
    DateOnly? RequestedOn,
    decimal? RestockingFeePercent,
    IReadOnlyList<ReturnLineRequest> Lines);
