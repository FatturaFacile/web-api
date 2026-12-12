// <copyright file="WeighbridgeTicket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A weighing ticket (table "weighbridge_tickets", Laravel "WeighbridgeTicket"): a vehicle crosses twice, or once when its stored tare
/// is used. The heavier weight is the gross whatever the direction. A closed ticket is billed once on a delivery note line.
/// </summary>
/// <param name="ticketNumber">The ticket number.</param>
/// <param name="vehicleId">The vehicle card.</param>
/// <param name="direction">The direction, "inbound" or "outbound".</param>
/// <param name="firstWeightKg">The first weight in kg.</param>
/// <param name="firstWeighedAt">When it was weighed (UTC).</param>
public sealed class WeighbridgeTicket(string ticketNumber, Guid vehicleId, string direction, decimal firstWeightKg, DateTime firstWeighedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a ticket waiting for its second weighing.</summary>
    public const string Open = "open";

    /// <summary>The status of a ticket with both weights.</summary>
    public const string Closed = "closed";

    /// <summary>The status of a ticket billed on a delivery note line.</summary>
    public const string Billed = "billed";

    /// <summary>The direction of goods that arrive.</summary>
    public const string Inbound = "inbound";

    /// <summary>The direction of goods that leave.</summary>
    public const string Outbound = "outbound";

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Open, Closed, Billed];

    /// <summary>Gets the directions.</summary>
    public static IReadOnlyList<string> Directions { get; } = [Inbound, Outbound];

    /// <summary>Gets the billing units.</summary>
    public static IReadOnlyList<string> BillingUnits { get; } = ["kg", "t", "m3"];

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the ticket number.</summary>
    public string TicketNumber { get; } = ticketNumber;

    /// <summary>Gets the vehicle card.</summary>
    public Guid VehicleId { get; } = vehicleId;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; } = direction;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = Open;

    /// <summary>Gets the customer or supplier.</summary>
    public Guid? ContactId { get; private set; }

    /// <summary>Gets the item that is weighed.</summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>Gets the first weight in kg.</summary>
    public decimal FirstWeightKg { get; } = firstWeightKg;

    /// <summary>Gets when the first weight was taken (UTC).</summary>
    public DateTime FirstWeighedAt { get; } = firstWeighedAt;

    /// <summary>Gets the second weight in kg.</summary>
    public decimal? SecondWeightKg { get; private set; }

    /// <summary>Gets when the second weight was taken (UTC).</summary>
    public DateTime? SecondWeighedAt { get; private set; }

    /// <summary>Gets a value indicating whether the tare stored on the vehicle card was used as second weight.</summary>
    public bool UsedStoredTare { get; private set; }

    /// <summary>Gets the gross weight in kg.</summary>
    public decimal? GrossKg { get; private set; }

    /// <summary>Gets the tare in kg.</summary>
    public decimal? TareKg { get; private set; }

    /// <summary>Gets the net weight in kg.</summary>
    public decimal? NetKg { get; private set; }

    /// <summary>Gets the delivery note line the ticket was billed on.</summary>
    public Guid? DeliveryNoteItemId { get; private set; }

    /// <summary>Gets the unit the ticket was billed in.</summary>
    public string? BillingUom { get; private set; }

    /// <summary>Gets the density of the load used to bill in cubic metres.</summary>
    public decimal? DensityKgM3 { get; private set; }

    /// <summary>Gets the quantity billed in the billing unit.</summary>
    public decimal? BilledQuantity { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the party and the item of a new ticket.
    /// </summary>
    /// <param name="contactId">The customer or supplier.</param>
    /// <param name="stockItemId">The item.</param>
    public void Describe(Guid? contactId, Guid? stockItemId)
    {
        ContactId = contactId;
        StockItemId = stockItemId;
    }

    /// <summary>
    /// Takes the second weight and closes the ticket: the heavier of the two weights is the gross, the other one the tare.
    /// </summary>
    /// <param name="secondWeightKg">The second weight in kg.</param>
    /// <param name="at">When it was taken (UTC).</param>
    /// <param name="usedStoredTare">Whether the weight is the tare stored on the vehicle card.</param>
    public void CloseWith(decimal secondWeightKg, DateTime at, bool usedStoredTare)
    {
        var firstIsHeavier = FirstWeightKg >= secondWeightKg;
        GrossKg = firstIsHeavier ? FirstWeightKg : secondWeightKg;
        TareKg = firstIsHeavier ? secondWeightKg : FirstWeightKg;
        NetKg = GrossKg - TareKg;
        SecondWeightKg = secondWeightKg;
        SecondWeighedAt = at;
        UsedStoredTare = usedStoredTare;
        Status = Closed;
    }

    /// <summary>
    /// Bills the ticket on a delivery note line.
    /// </summary>
    /// <param name="deliveryNoteItemId">The line.</param>
    /// <param name="billingUom">The billing unit.</param>
    /// <param name="densityKgM3">The density of the load, if it was used.</param>
    /// <param name="billedQuantity">The quantity billed.</param>
    public void BillOn(Guid deliveryNoteItemId, string billingUom, decimal? densityKgM3, decimal billedQuantity)
    {
        Status = Billed;
        DeliveryNoteItemId = deliveryNoteItemId;
        BillingUom = billingUom;
        DensityKgM3 = densityKgM3;
        BilledQuantity = billedQuantity;
    }
}
