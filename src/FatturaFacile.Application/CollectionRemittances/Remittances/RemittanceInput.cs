// <copyright file="RemittanceInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>The receivables and the terms of a remittance to create or simulate.</summary>
public sealed record RemittanceInput
{
    /// <summary>Gets the bank account.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the remittance type.</summary>
    public string? BatchType { get; init; }

    /// <summary>Gets the accounting mode; the one of the type by default.</summary>
    public string? AccountingMode { get; init; }

    /// <summary>Gets the installments.</summary>
    public IReadOnlyList<Guid> InstallmentIds { get; init; } = [];

    /// <summary>Gets the remittance day.</summary>
    public DateOnly? RemittanceDate { get; init; }

    /// <summary>Gets the collection day.</summary>
    public DateOnly? ExecutionDate { get; init; }

    /// <summary>Gets the advance percentage; the one of the credit line by default.</summary>
    public decimal? AdvancePercentage { get; init; }

    /// <summary>Gets the credit line.</summary>
    public Guid? CreditLineId { get; init; }

    /// <summary>Gets the days after the due date before the settlement.</summary>
    public int? GraceDays { get; init; }

    /// <summary>Gets the pain.008 version.</summary>
    public string? Pain008Version { get; init; }

    /// <summary>Gets the SIA code.</summary>
    public string? SiaCode { get; init; }

    /// <summary>Gets the name of the factor.</summary>
    public string? FactorName { get; init; }

    /// <summary>Gets the account of the factor.</summary>
    public string? FactorIban { get; init; }
}
