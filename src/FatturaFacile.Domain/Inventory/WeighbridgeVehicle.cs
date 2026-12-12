// <copyright file="WeighbridgeVehicle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A vehicle card of the weighbridge (table "weighbridge_vehicles", Laravel "WeighbridgeVehicle"): the plate, its card and the tare
/// stored from an earlier weighing, which spares the second pass.
/// </summary>
/// <param name="licensePlate">The licence plate.</param>
public sealed class WeighbridgeVehicle(string licensePlate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest plate.</summary>
    public const int PlateMaxLength = 30;

    /// <summary>The longest card number.</summary>
    public const int CardMaxLength = 50;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the licence plate.</summary>
    public string LicensePlate { get; } = licensePlate;

    /// <summary>Gets the card number.</summary>
    public string? CardNumber { get; private set; }

    /// <summary>Gets the owner of the vehicle (a contact).</summary>
    public Guid? ContactId { get; private set; }

    /// <summary>Gets the tare stored from an earlier weighing, in kg.</summary>
    public decimal? StoredTareKg { get; private set; }

    /// <summary>Gets the day the tare was recorded.</summary>
    public DateOnly? TareRecordedOn { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets a value indicating whether the card is in use.</summary>
    public bool IsActive { get; } = true;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the optional values of the card.
    /// </summary>
    /// <param name="cardNumber">The card number.</param>
    /// <param name="contactId">The owner.</param>
    /// <param name="storedTareKg">The stored tare.</param>
    /// <param name="tareRecordedOn">The day the tare was recorded.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(string? cardNumber, Guid? contactId, decimal? storedTareKg, DateOnly? tareRecordedOn, string? notes)
    {
        CardNumber = cardNumber;
        ContactId = contactId;
        StoredTareKg = storedTareKg;
        TareRecordedOn = tareRecordedOn;
        Notes = notes;
    }
}
