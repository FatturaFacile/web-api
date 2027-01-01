// <copyright file="VendorRatingAnnouncer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Tells the people who buy that a supplier dropped to tier C or BLOCKED. It runs after the rating is stored, so a failed
/// delivery is logged and never undoes it.
/// </summary>
/// <param name="memberships">The company memberships.</param>
/// <param name="users">The accounts.</param>
/// <param name="notifier">The transport.</param>
/// <param name="logger">The logger.</param>
public sealed partial class VendorRatingAnnouncer(
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    IVendorRatingNotifier notifier,
    ILogger<VendorRatingAnnouncer> logger)
{
    private static readonly string[] s_roles = ["owner", "admin", "purchasing", "procurement_manager", "quality"];

    /// <summary>Sends the notices of a stored rating.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="snapshot">The rating.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AnnounceAsync(Supplier supplier, VendorRatingSnapshot snapshot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(snapshot);
        return AnnounceCoreAsync(supplier, snapshot, cancellationToken);
    }

    [LoggerMessage(EventId = 2810, Level = LogLevel.Warning, Message = "The rating downgrade notice of supplier {SupplierId} could not be delivered")]
    private static partial void NoticeFailed(ILogger logger, Exception exception, Guid supplierId);

    private async Task AnnounceCoreAsync(Supplier supplier, VendorRatingSnapshot snapshot, CancellationToken cancellationToken)
    {
        var tenantId = supplier.TenantId;
        var members = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var member in members.Where(m => s_roles.Contains(m.Role, StringComparer.Ordinal)))
        {
            var user = await users.FindAsync(member.UserId, cancellationToken).ConfigureAwait(false);
            if (user is null || !user.IsActive || string.IsNullOrWhiteSpace(user.Email))
            {
                continue;
            }

            var notice = new VendorRatingDowngradeNotice(user.Email, user.Name, supplier.CompanyName, supplier.Id, snapshot.PreviousTier, snapshot.Tier!, VendorRatingMath.Text(snapshot.TotalScore), user.Locale);
            try
            {
                await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                NoticeFailed(logger, exception, supplier.Id);
            }
        }
    }
}
