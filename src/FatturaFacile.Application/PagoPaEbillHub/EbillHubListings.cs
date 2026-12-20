// <copyright file="EbillHubListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The grid columns of the lists of the eBill hub.</summary>
public static class EbillHubListings
{
    /// <summary>Gets the columns of the biller profiles.</summary>
    public static GridColumnMap<EbillBillerProfile> Billers { get; } = new GridColumnMap<EbillBillerProfile>()
        .Add("id", x => x.Id)
        .Add("company_id", x => x.CompanyId)
        .Add("biller_id", x => x.BillerId)
        .Add("biller_name", x => x.BillerName)
        .Add("network_partner", x => x.NetworkPartner)
        .Add("provider", x => x.Provider)
        .Add("fallback_channel", x => x.FallbackChannel)
        .Add("active", x => x.Active)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the subscriptions of the customers.</summary>
    public static GridColumnMap<EbillRecipientSubscription> Recipients { get; } = new GridColumnMap<EbillRecipientSubscription>()
        .Add("id", x => x.Id)
        .Add("customer_id", x => x.CustomerId)
        .Add("biller_profile_id", x => x.BillerProfileId)
        .Add("ebill_account_id", x => x.EbillAccountId)
        .Add("lookup_email", x => x.LookupEmail)
        .Add("lookup_uid", x => x.LookupUid)
        .Add("subscription_status", x => x.SubscriptionStatus)
        .Add("standing_approval_active", x => x.StandingApprovalActive)
        .Add("last_verified_at", x => x.LastVerifiedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the transmissions.</summary>
    public static GridColumnMap<EbillTransmission> Transmissions { get; } = new GridColumnMap<EbillTransmission>()
        .Add("id", x => x.Id)
        .Add("biller_profile_id", x => x.BillerProfileId)
        .Add("invoice_id", x => x.InvoiceId)
        .Add("customer_id", x => x.ContactId)
        .Add("transaction_id", x => x.SixTransactionId)
        .Add("fallback_method", x => x.FallbackMethod)
        .Add("delivered_at", x => x.DeliveredAt)
        .Add("approved_at", x => x.ApprovedAt)
        .Add("paid_at", x => x.PaidAt)
        .Add("created_at", x => x.CreatedAt);
}
