// <copyright file="ArubaFinancialState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The state of a financial communication at Aruba.</summary>
/// <param name="Status">The state, see <see cref="Domain.ArubaEInvoicing.ArubaFinancialCommunicationStatuses"/>.</param>
/// <param name="Result">The result of the processing.</param>
/// <param name="NotifyResult">The result of the notification.</param>
/// <param name="ElaboratedResult">The result of the elaboration at the Tax Agency.</param>
/// <param name="ReceiptAt">When the Tax Agency issued the receipt.</param>
/// <param name="PddAvailable">Whether the proof of preservation is available.</param>
/// <param name="Error">The error.</param>
public sealed record ArubaFinancialState(string Status, string? Result, string? NotifyResult, string? ElaboratedResult, DateTime? ReceiptAt, bool PddAvailable, string? Error);
