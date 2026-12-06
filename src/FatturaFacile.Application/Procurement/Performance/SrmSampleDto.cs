// <copyright file="SrmSampleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The size of the data a supplier rating was computed from.
/// </summary>
/// <param name="ReceiptLines">The receipt lines read.</param>
/// <param name="NcrCount">The non-conformance reports counted.</param>
/// <param name="NcrPenalty">The quality points the reports cost.</param>
/// <param name="OrderLines">The order lines with a list price read.</param>
/// <param name="MatchedInvoices">The invoices matched.</param>
/// <param name="BlockedInvoices">The invoices blocked.</param>
/// <param name="RfqInvitations">The RFQ invitations sent.</param>
/// <param name="RfqResponses">The RFQ invitations answered.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record SrmSampleDto(
    int ReceiptLines,
    int NcrCount,
    decimal NcrPenalty,
    int OrderLines,
    int MatchedInvoices,
    int BlockedInvoices,
    int RfqInvitations,
    int RfqResponses);
