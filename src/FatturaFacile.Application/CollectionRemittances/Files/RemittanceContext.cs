// <copyright file="RemittanceContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The creditor side of a bank file.</summary>
public sealed record RemittanceContext
{
    /// <summary>Gets the remittance type.</summary>
    public required string BatchType { get; init; }

    /// <summary>Gets the accounting mode.</summary>
    public required string AccountingMode { get; init; }

    /// <summary>Gets the number of the remittance.</summary>
    public required int BatchNumber { get; init; }

    /// <summary>Gets the remittance day.</summary>
    public required DateOnly RemittanceDate { get; init; }

    /// <summary>Gets the collection day.</summary>
    public required DateOnly ExecutionDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the name of the creditor.</summary>
    public required string CreditorName { get; init; }

    /// <summary>Gets the account of the creditor.</summary>
    public required string CreditorIban { get; init; }

    /// <summary>Gets the creation instant of the file.</summary>
    public required DateTime GeneratedAt { get; init; }

    /// <summary>Gets the VAT number or fiscal code of the creditor.</summary>
    public string CreditorFiscalId { get; init; } = string.Empty;

    /// <summary>Gets the BIC of the creditor bank.</summary>
    public string? CreditorBic { get; init; }

    /// <summary>Gets the SEPA creditor identifier or the Swiss participant number.</summary>
    public string? CreditorIdentifier { get; init; }

    /// <summary>Gets the SIA code of the CBI.</summary>
    public string? SiaCode { get; init; }

    /// <summary>Gets the name of the bank.</summary>
    public string BankName { get; init; } = string.Empty;

    /// <summary>Gets the advance percentage.</summary>
    public decimal AdvancePercentage { get; init; }

    /// <summary>Gets the advanced amount.</summary>
    public decimal AdvanceAmount { get; init; }

    /// <summary>Gets the name of the factor.</summary>
    public string? FactorName { get; init; }

    /// <summary>Gets the account of the factor.</summary>
    public string? FactorIban { get; init; }

    /// <summary>Gets the pain.008 version.</summary>
    public string Pain008Version { get; init; } = "001.08";

    /// <summary>Gets the party the claims are assigned to.</summary>
    public string Assignee => string.IsNullOrEmpty(FactorName) ? BankName : FactorName;
}
