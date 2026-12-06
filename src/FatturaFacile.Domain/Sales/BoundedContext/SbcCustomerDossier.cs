// <copyright file="SbcCustomerDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A customer dossier of the sales bounded context (table "sbc_customer_dossiers").
/// </summary>
public sealed class SbcCustomerDossier : BaseEnterpriseEntity, ITenantEntity
{

    private decimal _currentExposure;
    private decimal _overdueBalance;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the parent dossier identifier.
    /// </summary>
    public Guid? ParentDossierId { get; init; }

    /// <summary>
    /// Gets the contact identifier.
    /// </summary>
    public Guid? ContactId { get; init; }

    /// <summary>
    /// Gets the customer code.
    /// </summary>
    public string CustomerCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public string CompanyName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the hierarchy role.
    /// </summary>
    public string HierarchyRole { get; init; } = string.Empty;

    /// <summary>
    /// Gets the country.
    /// </summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the UID number.
    /// </summary>
    public string? UidNumber { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public string? VatNumber { get; init; }

    /// <summary>
    /// Gets the fiscal code.
    /// </summary>
    public string? FiscalCode { get; init; }

    /// <summary>
    /// Gets the SDI code.
    /// </summary>
    public string? SdiCode { get; init; }

    /// <summary>
    /// Gets the PEC email.
    /// </summary>
    public string? PecEmail { get; init; }

    /// <summary>
    /// Gets the QR IBAN.
    /// </summary>
    public string? QrIban { get; init; }

    /// <summary>
    /// Gets the addresses.
    /// </summary>
    public string? Addresses { get; init; }

    /// <summary>
    /// Gets the contacts.
    /// </summary>
    public string? Contacts { get; init; }

    /// <summary>
    /// Gets the credit limit.
    /// </summary>
    public decimal CreditLimit { get; init; }

    /// <summary>
    /// Gets the current exposure.
    /// </summary>
    public decimal CurrentExposure
    {
        get => _currentExposure;
        init => _currentExposure = value;
    }

    /// <summary>
    /// Gets the overdue balance.
    /// </summary>
    public decimal OverdueBalance
    {
        get => _overdueBalance;
        init => _overdueBalance = value;
    }

    /// <summary>
    /// Gets the insolvency status.
    /// </summary>
    public string InsolvencyStatus { get; init; } = string.Empty;

    /// <summary>
    /// Gets the risk score.
    /// </summary>
    public int RiskScore { get; init; }

    /// <summary>
    /// Gets the summary 360.
    /// </summary>
    public string? Summary360 { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Applies an online payment of the customer: the exposure and the overdue balance go down by the amount, never below zero.
    /// </summary>
    /// <param name="amount">The paid amount.</param>
    /// <returns>The exposure left after the payment.</returns>
    public decimal ApplyPayment(decimal amount)
    {
        _currentExposure = Math.Round(Math.Max(0m, _currentExposure - amount), 2, MidpointRounding.AwayFromZero);
        _overdueBalance = Math.Round(Math.Max(0m, _overdueBalance - amount), 2, MidpointRounding.AwayFromZero);
        return _currentExposure;
    }
}
