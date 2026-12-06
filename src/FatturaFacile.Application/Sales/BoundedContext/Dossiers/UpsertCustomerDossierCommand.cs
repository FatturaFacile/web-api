// <copyright file="UpsertCustomerDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// Registers a customer 360 dossier ("POST /api/v1/sales-bounded-context/dossiers").
/// </summary>
public sealed record UpsertCustomerDossierCommand : ICommand<SbcCustomerDossierDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the parent dossier identifier.
    /// </summary>
    public Optional<Guid?> ParentDossierId { get; init; }

    /// <summary>
    /// Gets the contact identifier.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the customer code.
    /// </summary>
    public Optional<string?> CustomerCode { get; init; }

    /// <summary>
    /// Gets the company name (required).
    /// </summary>
    public Optional<string?> CompanyName { get; init; }

    /// <summary>
    /// Gets the hierarchy role.
    /// </summary>
    public Optional<string?> HierarchyRole { get; init; }

    /// <summary>
    /// Gets the country (required).
    /// </summary>
    public Optional<string?> Country { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the UID number.
    /// </summary>
    public Optional<string?> UidNumber { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>
    /// Gets the fiscal code.
    /// </summary>
    public Optional<string?> FiscalCode { get; init; }

    /// <summary>
    /// Gets the SDI code.
    /// </summary>
    public Optional<string?> SdiCode { get; init; }

    /// <summary>
    /// Gets the PEC email.
    /// </summary>
    public Optional<string?> PecEmail { get; init; }

    /// <summary>
    /// Gets the QR IBAN.
    /// </summary>
    public Optional<string?> QrIban { get; init; }

    /// <summary>
    /// Gets the addresses.
    /// </summary>
    public Optional<JsonElement?> Addresses { get; init; }

    /// <summary>
    /// Gets the contacts.
    /// </summary>
    public Optional<JsonElement?> Contacts { get; init; }

    /// <summary>
    /// Gets the credit limit.
    /// </summary>
    public Optional<decimal?> CreditLimit { get; init; }

    /// <summary>
    /// Gets the current exposure.
    /// </summary>
    public Optional<decimal?> CurrentExposure { get; init; }

    /// <summary>
    /// Gets the overdue balance.
    /// </summary>
    public Optional<decimal?> OverdueBalance { get; init; }

    /// <summary>
    /// Gets the insolvency status.
    /// </summary>
    public Optional<string?> InsolvencyStatus { get; init; }

    /// <summary>
    /// Gets the risk score.
    /// </summary>
    public Optional<int?> RiskScore { get; init; }
}
