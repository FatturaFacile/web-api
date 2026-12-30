// <copyright file="GovObligationCompleteInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The fulfilment of an obligation; every member is optional.</summary>
/// <param name="CompletedOn">The day of the fulfilment, today when omitted.</param>
/// <param name="EvidenceDocumentId">The evidence document.</param>
/// <param name="Notes">The notes.</param>
public sealed record GovObligationCompleteInput(DateOnly? CompletedOn = null, Guid? EvidenceDocumentId = null, string? Notes = null);
