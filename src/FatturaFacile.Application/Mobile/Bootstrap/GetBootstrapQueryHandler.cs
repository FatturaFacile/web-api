// <copyright file="GetBootstrapQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Mobile.Bootstrap;

/// <summary>
/// Handles <see cref="GetBootstrapQuery"/>.
/// </summary>
/// <param name="users">The user directory.</param>
/// <param name="tenants">The companies.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="documents">The documents of the employee drawers.</param>
/// <param name="manifests">The offline cache manifests.</param>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="approvals">The approval workflow gateway.</param>
/// <param name="attendance">The attendance source.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The mobile settings.</param>
public sealed class GetBootstrapQueryHandler(
    IUserDirectory users,
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    IRepository<PayslipDocument> documents,
    IRepository<MobileOfflineCacheManifest> manifests,
    CurrentDeviceResolver resolver,
    IMobileApprovalGateway approvals,
    IMobileAttendanceSource attendance,
    ICurrentUserService currentUser,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IOptions<MobileOptions> options) : IRequestHandler<GetBootstrapQuery, IReadOnlyDictionary<string, object?>>
{
    private static readonly string[] AdminRoles = [TenantRoles.Admin, TenantRoles.Owner];

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetBootstrapQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static List<string> Workspaces(IReadOnlyCollection<string> roles, bool hasApprovals)
    {
        List<string> workspaces = [MobileWorkspaces.Employee];
        if (roles.Intersect(AdminRoles, StringComparer.Ordinal).Any())
        {
            workspaces.AddRange(MobileWorkspaces.Roles.Keys);
            return workspaces;
        }

        foreach (var (workspace, candidates) in MobileWorkspaces.Roles)
        {
            if (roles.Intersect(candidates, StringComparer.Ordinal).Any())
            {
                workspaces.Add(workspace);
            }
        }

        if (hasApprovals && !workspaces.Contains(MobileWorkspaces.Manager, StringComparer.Ordinal))
        {
            workspaces.Add(MobileWorkspaces.Manager);
        }

        return workspaces;
    }

    private static string Iso(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture);

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var tenantId = tenant.TenantId ?? throw new BadRequestException("tenant_required", "No company is active.");
        var info = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        var company = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("tenant", tenantId);
        var membership = (await memberships.ListAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        IReadOnlyCollection<string> roles = membership is null ? [] : [membership.Role.ToLowerInvariant()];
        var device = await resolver.FindAsync(cancellationToken).ConfigureAwait(false);
        var pending = await approvals.CountPendingAsync(userId, roles, cancellationToken).ConfigureAwait(false);
        var workspaces = Workspaces(roles, pending > 0);
        var modules = workspaces.SelectMany(w => MobileWorkspaces.Modules.GetValueOrDefault(w) ?? []).Distinct(StringComparer.Ordinal).ToList();
        var minimum = options.Value.MinAppVersion;
        var unread = await documents.CountAsync(d => d.UserId == userId && d.PublishedAt != null && d.ReadAt == null, cancellationToken).ConfigureAwait(false);
        var today = await attendance.ReadAsync(userId, cancellationToken).ConfigureAwait(false);
        var held = device is null
            ? []
            : (await manifests.ListAsync(m => m.MobileDeviceSessionId == device.Id, cancellationToken).ConfigureAwait(false)).OrderBy(m => m.EntityName, StringComparer.Ordinal).ToList();

        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["server_time"] = Iso(clock.UtcNow),
            ["user"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = info.Id,
                ["name"] = info.Name,
                ["email"] = info.Email,
                ["locale"] = info.Locale,
                ["roles"] = roles,
            },
            ["tenant"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = company.Id,
                ["name"] = company.Name,
                ["country"] = company.Country,
                ["default_currency"] = company.DefaultCurrency,
            },
            ["locales"] = MobileWorkspaces.SupportedLocales,
            ["workspaces"] = workspaces,
            ["modules"] = modules,
            ["app"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["min_version"] = minimum,
                ["update_required"] = device?.AppVersion is { } version && MobileVersion.IsOlder(version, minimum),
            },
            ["device"] = device is null
                ? null
                : new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["id"] = device.Id,
                    ["device_id"] = device.DeviceId,
                    ["platform"] = device.Platform,
                    ["biometric_enrolled"] = device.BiometricEnrolled,
                    ["push_registered"] = device.PushToken is not null,
                },
            ["badges"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["pending_approvals"] = pending,
                ["unread_documents"] = unread,
            },
            ["attendance"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["open_entry"] = today.OpenEntry,
                ["work_sites"] = today.WorkSites,
                ["upcoming_shifts"] = today.UpcomingShifts,
            },
            ["sync"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["entities"] = MobileSyncEntities.Names,
                ["page_size"] = options.Value.SyncPageSize,
                ["manifest"] = held.ConvertAll(m => new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["entity_name"] = m.EntityName,
                    ["last_synced_at"] = m.LastSyncedAt,
                    ["record_count"] = m.RecordCount,
                    ["storage_bytes"] = m.StorageBytes,
                }),
            },
        };
    }
}
