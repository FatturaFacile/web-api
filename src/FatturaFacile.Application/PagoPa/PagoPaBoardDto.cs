// <copyright file="PagoPaBoardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>What is still open in the reconciliation of the payments of PagoPA.</summary>
public sealed record PagoPaBoardDto
{
    /// <summary>Gets the published debt positions that are not paid in full, oldest due date first.</summary>
    public IReadOnlyList<PagoPaDebtPositionDto> OpenPositions { get; init; } = [];

    /// <summary>Gets the receipts that are not reconciled, newest first.</summary>
    public IReadOnlyList<PagoPaRtReceiptDto> PendingReceipts { get; init; } = [];

    /// <summary>Gets the flows of the settlement that are not reconciled, newest first.</summary>
    public IReadOnlyList<PagoPaFdrFlowDto> OpenFlows { get; init; } = [];

    /// <summary>Gets the bank credits no flow is matched with, newest first.</summary>
    public IReadOnlyList<PagoPaBankCreditDto> BankCredits { get; init; } = [];
}
