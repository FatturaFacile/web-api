// <copyright file="OpenBankingPayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A payment initiated through an open banking provider, table "open_banking_payments" (Laravel "OpenBankingPayment").
/// </summary>
public sealed class OpenBankingPayment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name of a creditor and remittance information.</summary>
    public const int TextMaxLength = 140;

    /// <summary>The longest status.</summary>
    public const int StatusMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenBankingPayment"/> class.
    /// </summary>
    /// <param name="consentId">The consent the payment leaves from.</param>
    /// <param name="debtorIban">The IBAN of the account.</param>
    /// <param name="creditorIban">The IBAN of the creditor.</param>
    /// <param name="creditorName">The name of the creditor.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency.</param>
    public OpenBankingPayment(Guid consentId, string debtorIban, string creditorIban, string creditorName, decimal amount, string currency)
    {
        ConsentId = consentId;
        DebtorIban = CatalogText.Required(debtorIban, 34, nameof(debtorIban));
        CreditorIban = CatalogText.Required(creditorIban, 34, nameof(creditorIban));
        CreditorName = CatalogText.Required(creditorName, TextMaxLength, nameof(creditorName));
        Amount = amount;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        ExternalPaymentId = string.Empty;
        Status = string.Empty;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenBankingPayment"/> class for the persistence layer.
    /// </summary>
    private OpenBankingPayment()
    {
        DebtorIban = CreditorIban = CreditorName = Currency = ExternalPaymentId = Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the consent.</summary>
    public Guid ConsentId { get; }

    /// <summary>Gets the supplier invoice the payment pays, if any.</summary>
    public Guid? PassiveInvoiceId { get; private set; }

    /// <summary>Gets the IBAN of the account that pays.</summary>
    public string DebtorIban { get; }

    /// <summary>Gets the IBAN of the creditor.</summary>
    public string CreditorIban { get; }

    /// <summary>Gets the name of the creditor.</summary>
    public string CreditorName { get; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the remittance information.</summary>
    public string? RemittanceInformation { get; private set; }

    /// <summary>Gets the identifier of the payment at the provider.</summary>
    public string ExternalPaymentId { get; private set; }

    /// <summary>Gets the status the provider gives.</summary>
    public string Status { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the invoice and the remittance information.</summary>
    /// <param name="passiveInvoiceId">The supplier invoice, if any.</param>
    /// <param name="remittanceInformation">The remittance information, if any.</param>
    public void Describe(Guid? passiveInvoiceId, string? remittanceInformation)
    {
        PassiveInvoiceId = passiveInvoiceId;
        RemittanceInformation = CatalogText.Optional(remittanceInformation, TextMaxLength, nameof(remittanceInformation));
    }

    /// <summary>Records the answer of the provider.</summary>
    /// <param name="externalPaymentId">The identifier at the provider.</param>
    /// <param name="status">The status.</param>
    public void Accept(string externalPaymentId, string status)
    {
        ExternalPaymentId = CatalogText.Required(externalPaymentId, OpenBankingConsent.ExternalIdMaxLength, nameof(externalPaymentId));
        ChangeStatus(status);
    }

    /// <summary>Records the status the provider gives now.</summary>
    /// <param name="status">The status.</param>
    public void ChangeStatus(string status) => Status = CatalogText.Required(status, StatusMaxLength, nameof(status));
}
