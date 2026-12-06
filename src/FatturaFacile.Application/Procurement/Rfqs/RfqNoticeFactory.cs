// <copyright file="RfqNoticeFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Builds the notices of an RFQ operation: the recipient of each invited supplier and the buying company name.
/// </summary>
/// <param name="suppliers">The supplier repository.</param>
/// <param name="recipients">The recipient resolver.</param>
/// <param name="tenantRecords">The tenant repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RfqNoticeFactory(IRepository<Supplier> suppliers, RfqRecipientResolver recipients, IRepository<Tenant> tenantRecords, ITenantProvider tenants)
{
    private const string FallbackCompany = "FatturaFacile";

    /// <summary>
    /// Builds the notice of one invitation.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="invitation">The invitation.</param>
    /// <param name="kind">The kind of notice.</param>
    /// <param name="extras">The parts that depend on the kind.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice, or <see langword="null"/> when the invited supplier no longer exists.</returns>
    public Task<RfqNotice?> BuildAsync(Rfq rfq, RfqInvitation invitation, RfqNoticeKind kind, RfqNoticeExtras extras, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(invitation);
        ArgumentNullException.ThrowIfNull(extras);
        return BuildCoreAsync(rfq, invitation, kind, extras, cancellationToken);
    }

    /// <summary>
    /// Finds the buying company name (the legal name, else the name of the tenant).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company name.</returns>
    public async Task<string> BuyerCompanyAsync(CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId is { } id ? await tenantRecords.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant is null ? FallbackCompany : NameOf(tenant);
    }

    private static string NameOf(Tenant tenant) => string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName;

    private async Task<RfqNotice?> BuildCoreAsync(Rfq rfq, RfqInvitation invitation, RfqNoticeKind kind, RfqNoticeExtras extras, CancellationToken cancellationToken)
    {
        if (await suppliers.GetByIdAsync(invitation.SupplierId, cancellationToken).ConfigureAwait(false) is not { } supplier)
        {
            return null;
        }

        var recipient = await recipients.ResolveAsync(supplier, cancellationToken).ConfigureAwait(false);
        return new RfqNotice
        {
            Kind = kind,
            RfqId = rfq.Id,
            RfqNumber = rfq.RfqNumber,
            RfqTitle = rfq.Title,
            BuyerCompany = await BuyerCompanyAsync(cancellationToken).ConfigureAwait(false),
            SupplierId = supplier.Id,
            SupplierName = recipient.SupplierName,
            Email = recipient.Email,
            Locale = recipient.Locale,
            Token = extras.Token,
            Deadline = extras.Deadline,
            Reason = extras.Reason,
            IsPartialAward = extras.IsPartialAward,
            PurchaseOrderNumbers = extras.PurchaseOrderNumbers,
        };
    }
}
