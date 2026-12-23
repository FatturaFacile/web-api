// <copyright file="SaveSelfInvoiceSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Changes the settings of the self-invoices of the company; a field that is not sent keeps its value (Laravel "UpdateEsterometroSettingsRequest").</summary>
public sealed record SaveSelfInvoiceSettingsCommand : ICommand<SelfInvoiceSettingDto>, ITransactionalRequest
{
    /// <summary>Gets how self-invoices are generated.</summary>
    public Optional<string?> AutoGenerateMode { get; init; }

    /// <summary>Gets whether the VAT registers are posted on validation.</summary>
    public Optional<bool?> AutoPostVatRegisters { get; init; }

    /// <summary>Gets whether the neutral ledger entry is booked.</summary>
    public Optional<bool?> AutoPostJournal { get; init; }

    /// <summary>Gets the sectional of the sales register.</summary>
    public Optional<string?> SalesVatSectionCode { get; init; }

    /// <summary>Gets the sectional of the purchase register.</summary>
    public Optional<string?> PurchaseVatSectionCode { get; init; }

    /// <summary>Gets the prefix of the document numbers.</summary>
    public Optional<string?> NumberingPrefix { get; init; }

    /// <summary>Gets the width of the sequence in the document numbers.</summary>
    public Optional<int?> NumberingPadding { get; init; }

    /// <summary>Gets the default recipient code.</summary>
    public Optional<string?> DefaultRecipientCode { get; init; }

    /// <summary>Gets whether the recipient code of the company is used.</summary>
    public Optional<bool?> UseTenantSdiCode { get; init; }

    /// <summary>Gets the signature format.</summary>
    public Optional<string?> SignatureFormat { get; init; }

    /// <summary>Gets the clearing account; <see langword="null"/> clears it.</summary>
    public Optional<Guid?> ClearingAccountId { get; init; }

    /// <summary>Gets the account of the VAT that cannot be deducted; <see langword="null"/> clears it.</summary>
    public Optional<Guid?> NonDeductibleAccountId { get; init; }
}
