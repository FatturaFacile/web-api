// <copyright file="SaveSelfInvoiceRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Creates a classification rule of the company, or changes one (Laravel "StoreClassificationRuleRequest"). On a change the
/// optional fields that are not sent keep their value; the required ones are always sent.
/// </summary>
public sealed record SaveSelfInvoiceRuleCommand : ICommand<SelfInvoiceRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule to change; <see langword="null"/> to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the document type the rule suggests.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the supplier region.</summary>
    public string? SupplierRegion { get; init; }

    /// <summary>Gets the supplier country.</summary>
    public Optional<string?> SupplierCountryCode { get; init; }

    /// <summary>Gets the transaction nature.</summary>
    public string? TransactionNature { get; init; }

    /// <summary>Gets the prefix of the VAT nature of the supplier invoice.</summary>
    public Optional<string?> SourceVatNaturePrefix { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? DefaultVatRate { get; init; }

    /// <summary>Gets the VAT nature of a line without VAT.</summary>
    public Optional<string?> DefaultVatNature { get; init; }

    /// <summary>Gets the percentage of the VAT that can be deducted.</summary>
    public decimal? DefaultDeductibilityPercent { get; init; }

    /// <summary>Gets the issuer of the document.</summary>
    public Optional<string?> SoggettoEmittente { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the legal reference.</summary>
    public Optional<string?> LegalReference { get; init; }

    /// <summary>Gets a value indicating whether the rule is used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
