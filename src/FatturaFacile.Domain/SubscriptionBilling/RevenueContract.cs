// <copyright file="RevenueContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The IFRS 15 revenue contract of a subscription (table "sub_revenue_contracts", Laravel "RevenueContract"): the transaction price of
/// everything invoiced so far, spread over its performance obligations.
/// </summary>
public sealed class RevenueContract : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The status of a contract in force.</summary>
    public const string ActiveStatus = "active";

    /// <summary>
    /// Initializes a new instance of the <see cref="RevenueContract"/> class.
    /// </summary>
    /// <param name="contractNumber">The number, "REV-" and the subscription number.</param>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="inceptionDate">The first day of the subscription.</param>
    /// <param name="terminationDate">The last day of the committed term.</param>
    public RevenueContract(string contractNumber, Guid subscriptionId, string currency, DateOnly inceptionDate, DateOnly? terminationDate)
    {
        ArgumentNullException.ThrowIfNull(contractNumber);
        ArgumentNullException.ThrowIfNull(currency);
        ContractNumber = contractNumber;
        SubscriptionId = subscriptionId;
        Currency = currency;
        InceptionDate = inceptionDate;
        TerminationDate = terminationDate;
        Status = ActiveStatus;
    }

    /// <summary>Initializes a new instance of the <see cref="RevenueContract"/> class for the persistence layer.</summary>
    private RevenueContract()
    {
        ContractNumber = string.Empty;
        Currency = "EUR";
        Status = ActiveStatus;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the number.</summary>
    public string ContractNumber { get; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the transaction price: the net amount of everything invoiced and credited.</summary>
    public decimal TotalTransactionPrice { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the first day of the subscription.</summary>
    public DateOnly InceptionDate { get; }

    /// <summary>Gets the last day of the committed term.</summary>
    public DateOnly? TerminationDate { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Adds the net amount of a document to the transaction price.</summary>
    /// <param name="amount">The net amount, negative for a credit.</param>
    /// <param name="terminationDate">The last day of the committed term.</param>
    public void AddTransactionPrice(decimal amount, DateOnly? terminationDate)
    {
        TotalTransactionPrice = SubscriptionMoney.Round2(TotalTransactionPrice + amount);
        TerminationDate = terminationDate;
    }
}
