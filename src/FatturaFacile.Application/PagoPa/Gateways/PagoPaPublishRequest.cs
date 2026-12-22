// <copyright file="PagoPaPublishRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>A debt position handed to GPD.</summary>
/// <param name="Iupd">The unique identifier of the position.</param>
/// <param name="CreditorFiscalCode">The fiscal code of the creditor.</param>
/// <param name="CreditorName">The name of the creditor.</param>
/// <param name="StationId">The station of the intermediary.</param>
/// <param name="DebtorName">The name of the debtor.</param>
/// <param name="DebtorFiscalCode">The fiscal code of the debtor.</param>
/// <param name="Causale">The reason of the payment.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="ValidityDate">The last day the notice can be paid.</param>
/// <param name="Payments">The payment options.</param>
public sealed record PagoPaPublishRequest(
    string Iupd,
    string CreditorFiscalCode,
    string CreditorName,
    string StationId,
    string DebtorName,
    string? DebtorFiscalCode,
    string? Causale,
    DateOnly DueDate,
    DateOnly? ValidityDate,
    IReadOnlyList<PagoPaPublishPayment> Payments);
