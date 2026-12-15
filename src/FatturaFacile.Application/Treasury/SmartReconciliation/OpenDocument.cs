// <copyright file="OpenDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>An open receivable or payable the engine can propose.</summary>
/// <param name="Id">The document.</param>
/// <param name="Type">"invoice" or "passive_invoice".</param>
/// <param name="Number">The document number.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Due">The open balance.</param>
/// <param name="ContactId">The customer or supplier.</param>
/// <param name="QrReference">The QR or creditor reference of the document.</param>
public sealed record OpenDocument(Guid Id, string Type, string Number, string Currency, decimal Due, Guid ContactId, string? QrReference);
