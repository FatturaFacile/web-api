// <copyright file="GenerateSelfInvoiceFromPassiveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Generates the self-invoice or integration of a supplier invoice (Laravel "generateFromPassiveInvoice"): the classification
/// gives the type and the VAT, the options replace what the user wants to change.
/// </summary>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
public sealed record GenerateSelfInvoiceFromPassiveCommand(Guid PassiveInvoiceId) : ICommand<SelfInvoiceDto>, ITransactionalRequest
{
    /// <summary>Gets the document type chosen instead of the suggested one.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the nature of the transaction chosen instead of the inferred one.</summary>
    public string? TransactionNature { get; init; }

    /// <summary>Gets what triggers a regularization.</summary>
    public string? RegularizationTrigger { get; init; }

    /// <summary>Gets the date of the integration; today when not sent.</summary>
    public DateOnly? IntegrationDate { get; init; }

    /// <summary>Gets the exchange rate to the euro chosen by the user.</summary>
    public decimal? ExchangeRate { get; init; }

    /// <summary>Gets the VAT rate that replaces the one of the rules.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the percentage of the VAT that can be deducted, replacing the one of the rules.</summary>
    public decimal? DeductibilityPercent { get; init; }

    /// <summary>Gets the reason of the choice of a type other than the suggested one.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the file is validated and the VAT registers are posted at once.</summary>
    public bool ValidateAndReconcile { get; init; }

    /// <summary>Gets a value indicating whether the answer carries the FatturaPA file (the "include_xml" flag).</summary>
    public bool IncludeXml { get; init; }

    /// <summary>Gets a value indicating whether a second self-invoice of the same supplier invoice is allowed.</summary>
    public bool AllowDuplicate { get; init; }
}
