// <copyright file="AsnAnnouncer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Tells the buyer of the order and the warehouse that a supplier announced a shipment. A mail that cannot be delivered
/// never undoes the submission.
/// </summary>
/// <param name="memberships">The members of the company.</param>
/// <param name="users">The user directory.</param>
/// <param name="notifier">The mail sender.</param>
/// <param name="logger">The logger.</param>
public sealed partial class AsnAnnouncer(
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    IAsnNotifier notifier,
    ILogger<AsnAnnouncer> logger)
{
    private static readonly string[] BuyerRoles = ["owner", "admin", "purchasing", "procurement_manager"];

    private static readonly string[] WarehouseRoles = ["warehouse"];

    /// <summary>Announces a submitted notice.</summary>
    /// <param name="asn">The notice.</param>
    /// <param name="order">Its order.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SubmittedAsync(SupplierAsn asn, PurchaseOrder order, Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asn);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(supplier);
        return TellAsync(asn, order, supplier, cancellationToken);
    }

    [LoggerMessage(EventId = 2822, Level = LogLevel.Warning, Message = "The mail about shipping notice {AsnId} could not be delivered")]
    private static partial void NoticeFailed(ILogger logger, Exception exception, Guid asnId);

    private async Task TellAsync(SupplierAsn asn, PurchaseOrder order, Supplier supplier, CancellationToken cancellationToken)
    {
        var tenantId = supplier.TenantId;
        var members = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var creator = members.Where(m => m.UserId == order.CreatedBy).ToList();
        var buyers = creator.Count > 0 ? creator : [.. members.Where(m => BuyerRoles.Contains(m.Role, StringComparer.Ordinal))];
        foreach (var userId in buyers.Concat(members.Where(m => WarehouseRoles.Contains(m.Role, StringComparer.Ordinal))).Select(m => m.UserId).Distinct())
        {
            var user = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false);
            if (user?.IsActive != true || string.IsNullOrWhiteSpace(user.Email))
            {
                continue;
            }

            var notice = new AsnNotice(user.Email, user.Name, supplier.CompanyName, asn.Id, asn.AsnNumber, order.OrderNumber, asn.SupplierDdtNumber, asn.ExpectedArrivalDate, user.Locale);
            try
            {
                await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                NoticeFailed(logger, exception, asn.Id);
            }
        }
    }
}
