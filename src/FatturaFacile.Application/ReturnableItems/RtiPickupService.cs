// <copyright file="RtiPickupService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Pickup requests of the counterparties, from the office or the portal.</summary>
/// <param name="requests">Pickup requests of the company.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="units">Serialized units of the company.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="tenantProvider">Holds the company of the request.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="texts">Reads the seeded texts.</param>
/// <param name="numbers">Issues the document numbers.</param>
/// <param name="calendar">Calendar of the company.</param>
[method: System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class RtiPickupService(
    IRepository<RtiPickupRequest> requests,
    IRepository<RtiCustodyBalance> balances,
    IRepository<RtiSerializedUnit> units,
    IRepository<TenantMembership> memberships,
    IRepository<UserNotification> notifications,
    ITenantProvider tenantProvider,
    RtiViews views,
    RtiTexts texts,
    RtiNumbers numbers,
    ITenantCalendar calendar)
{
    private static readonly string[] Roles = ["owner", "admin", "operations_manager", "warehouse_manager", "logistics_manager"];

    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>The view of a request.</summary>
    /// <param name="r">Row to map.</param>
    /// <param name="name">The name.</param>
    /// <returns>The pickup.</returns>
    public static RtiPickupDto View(RtiPickupRequest r, string? name)
    {
        ArgumentNullException.ThrowIfNull(r);
        var items = JsonSerializer.Deserialize<List<RtiPickupItemDto>>(r.ItemsJson, Json) ?? [];
        return new RtiPickupDto(r.Id, r.RequestNumber, r.CounterpartyType, r.CounterpartyId, name, r.RequestedPickupDate, r.PreferredTimeWindow, r.Status, items, r.Notes, r.RouteReference, r.ScheduledFor, r.CompletedAt, r.RequestedVia);
    }

    /// <summary>Records a request and tells the logistics roles.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Identifier of the counterparty contact.</param>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="via">The via.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the pickup.</returns>
    public Task<RtiPickupDto> CreateAsync(string counterpartyType, Guid counterpartyId, RtiPickupInput input, string via, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CreateCoreAsync(counterpartyType, counterpartyId, input, via, cancellationToken);
    }

    private async Task<RtiPickupItemDto> ItemAsync(string counterpartyType, Guid counterpartyId, RtiPickupItemInput item, CancellationToken cancellationToken)
    {
        var type = await views.TypeAsync(item.ContainerTypeId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var serials = (item.Serials ?? []).Select(s => s.Trim()).Where(s => s.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        var held = (await balances.ListAsync(
            b => b.CounterpartyType == counterpartyType && b.CounterpartyId == counterpartyId && b.ContainerTypeId == type.Id,
            cancellationToken).ConfigureAwait(false)).Sum(b => b.QuantityInCustody);
        var quantity = serials.Count == 0 ? item.Quantity.GetValueOrDefault() : serials.Count;
        if (quantity <= 0m)
        {
            throw RtiViolations.Rule("QUANTITY_POSITIVE");
        }

        if (quantity > held)
        {
            throw RtiViolations.Rule("PICKUP_EXCEEDS_CUSTODY", ("container_type", type.Code), ("requested", quantity), ("in_custody", held));
        }

        if (serials.Count > 0)
        {
            var owned = await units.CountAsync(
                u => serials.Contains(u.SerialNumber) && u.ContainerTypeId == type.Id && u.HolderType == counterpartyType && u.HolderId == counterpartyId,
                cancellationToken).ConfigureAwait(false);
            if (owned != serials.Count)
            {
                throw RtiViolations.Rule("PICKUP_SERIAL_NOT_HELD", ("container_type", type.Code));
            }
        }

        return new RtiPickupItemDto(type.Id, type.Code, type.Name, quantity, serials);
    }

    private async Task NotifyAsync(RtiPickupRequest request, string? name, decimal quantity, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId.GetValueOrDefault();
        var recipients = await memberships.ListAsync(
            m => m.TenantId == tenantId && m.SuspendedAt == null && Roles.Contains(m.Role),
            cancellationToken).ConfigureAwait(false);
        if (recipients.Count == 0)
        {
            return;
        }

        (string Name, object? Value)[] values =
        [
            ("counterparty_name", name),
            ("quantity", quantity),
            ("requested_pickup_date", request.RequestedPickupDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
            ("request_number", request.RequestNumber),
        ];
        var title = await texts.TextAsync("NOTIFY.TITLE_PICKUP_REQUESTED", cancellationToken, values).ConfigureAwait(false);
        var body = await texts.TextAsync("NOTIFY.BODY_PICKUP_REQUESTED", cancellationToken, values).ConfigureAwait(false);
        foreach (var userId in recipients.Select(m => m.UserId).Distinct())
        {
            var notification = new UserNotification
            {
                UserId = userId,
                Type = "rti_pickup_requested",
                Category = "rti",
                Title = title,
                Body = body,
                Url = "/rti/pickup-requests",
            };
            notification.AssignTenant(tenantId);
            await notifications.AddAsync(notification, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<RtiPickupDto> CreateCoreAsync(string counterpartyType, Guid counterpartyId, RtiPickupInput input, string via, CancellationToken cancellationToken)
    {
        var contact = await views.ContactAsync(counterpartyId, "counterparty_id", cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (input.RequestedPickupDate is not { } date || date < today)
        {
            throw RequestValidationException.ForField("requested_pickup_date", "The requested pickup date must be today or later.");
        }

        if (input.Items is not { Count: > 0 and <= 100 })
        {
            throw RtiViolations.Rule("NO_ITEMS");
        }

        var items = new List<RtiPickupItemDto>();
        foreach (var item in input.Items)
        {
            items.Add(await ItemAsync(counterpartyType, counterpartyId, item, cancellationToken).ConfigureAwait(false));
        }

        var request = new RtiPickupRequest
        {
            RequestNumber = await numbers.NextAsync("rtp", cancellationToken).ConfigureAwait(false),
            CounterpartyType = counterpartyType,
            CounterpartyId = counterpartyId,
            RequestedPickupDate = date,
            PreferredTimeWindow = input.PreferredTimeWindow,
            ItemsJson = JsonSerializer.Serialize(items, Json),
            Notes = input.Notes,
            RequestedVia = via,
        };
        await requests.AddAsync(request, cancellationToken).ConfigureAwait(false);
        await NotifyAsync(request, contact?.DisplayName, items.Sum(i => i.Quantity), cancellationToken).ConfigureAwait(false);
        return View(request, contact?.DisplayName);
    }
}
