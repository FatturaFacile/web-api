// <copyright file="NomadismMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// A nomadism movement or a sale or purchase of hives, swarms, nuclei or queens, with its accompanying
/// document number ("bee_nomadism_movements").
/// </summary>
public sealed class NomadismMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the accompanying document number.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the movement kind.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the origin apiary.</summary>
    public Guid OriginApiaryId { get; set; }

    /// <summary>Gets or sets the destination apiary.</summary>
    public Guid? DestinationApiaryId { get; set; }

    /// <summary>Gets or sets the destination outside the registry.</summary>
    public string? DestinationLabel { get; set; }

    /// <summary>Gets or sets the destination registry code.</summary>
    public string? DestinationRegistryCode { get; set; }

    /// <summary>Gets or sets the counterpart of a sale or purchase.</summary>
    public string? Counterpart { get; set; }

    /// <summary>Gets or sets the target flora.</summary>
    public string? TargetFlora { get; set; }

    /// <summary>Gets or sets what is moved.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of units.</summary>
    public int Quantity { get; set; }

    /// <summary>Gets or sets the vehicle plate.</summary>
    public string? VehiclePlate { get; set; }

    /// <summary>Gets or sets the departure date.</summary>
    public DateOnly DepartureDate { get; set; }

    /// <summary>Gets or sets the arrival date.</summary>
    public DateOnly? ArrivalDate { get; set; }

    /// <summary>Gets or sets the return date.</summary>
    public DateOnly? ReturnDate { get; set; }

    /// <summary>Gets or sets the movement status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets free notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
