// <copyright file="HealthExpenseExportRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>One exported expense, with the field names of the published Sistema TS document.</summary>
public sealed record HealthExpenseExportRow
{
    /// <summary>Gets the VAT number of the issuer.</summary>
    [JsonPropertyName("pIva")]
    public string IssuerVatNumber { get; init; } = string.Empty;

    /// <summary>Gets the issue date.</summary>
    [JsonPropertyName("dataEmissione")]
    public string IssueDate { get; init; } = string.Empty;

    /// <summary>Gets the device.</summary>
    [JsonPropertyName("dispositivo")]
    public string Device { get; init; } = string.Empty;

    /// <summary>Gets the document number.</summary>
    [JsonPropertyName("numDocumento")]
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the payment date.</summary>
    [JsonPropertyName("dataPagamento")]
    public string PaymentDate { get; init; } = string.Empty;

    /// <summary>Gets "1" for an advance payment.</summary>
    [JsonPropertyName("flagPagamentoAnticipato")]
    public string AdvancePaymentFlag { get; init; } = string.Empty;

    /// <summary>Gets the operation.</summary>
    [JsonPropertyName("flagOperazione")]
    public string Operation { get; init; } = string.Empty;

    /// <summary>Gets the fiscal code of the citizen; empty when the patient opposes.</summary>
    [JsonPropertyName("cfCittadino")]
    public string CitizenFiscalCode { get; init; } = string.Empty;

    /// <summary>Gets the expense type.</summary>
    [JsonPropertyName("tipoSpesa")]
    public string ExpenseType { get; init; } = string.Empty;

    /// <summary>Gets the expense type flag.</summary>
    [JsonPropertyName("flagTipoSpesa")]
    public string ExpenseFlag { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    [JsonPropertyName("importo")]
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the VAT rate.</summary>
    [JsonPropertyName("aliquotaIVA")]
    public string TaxRate { get; init; } = string.Empty;

    /// <summary>Gets the VAT nature.</summary>
    [JsonPropertyName("naturaIVA")]
    public string VatNature { get; init; } = string.Empty;

    /// <summary>Gets "SI" or "NO".</summary>
    [JsonPropertyName("pagamentoTracciato")]
    public string TraceablePayment { get; init; } = string.Empty;

    /// <summary>Gets the document kind.</summary>
    [JsonPropertyName("tipoDocumento")]
    public string DocumentKind { get; init; } = string.Empty;

    /// <summary>Gets "1" when the patient opposes, otherwise "0".</summary>
    [JsonPropertyName("flagOpposizione")]
    public string OppositionFlag { get; init; } = string.Empty;

    /// <summary>Gets the values in the column order of the CSV file.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<string> Values() =>
    [
        IssuerVatNumber, IssueDate, Device, DocumentNumber, PaymentDate, AdvancePaymentFlag, Operation, CitizenFiscalCode, ExpenseType,
        ExpenseFlag, Amount, TaxRate, VatNature, TraceablePayment, DocumentKind, OppositionFlag,
    ];
}
