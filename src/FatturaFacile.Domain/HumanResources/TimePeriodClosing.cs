// <copyright file="TimePeriodClosing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The closing of a month of working time: no record of a closed month can be added, corrected or deleted.</summary>
public sealed class TimePeriodClosing : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The month is closed.</summary>
    public const string StatusClosed = "closed";

    /// <summary>The month was closed and opened again.</summary>
    public const string StatusReopened = "reopened";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1 to 12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = StatusClosed;

    /// <summary>Gets or sets the instant of the closing.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed the month.</summary>
    public Guid? ClosedByUserId { get; set; }

    /// <summary>Gets or sets the instant of the reopening.</summary>
    public DateTime? ReopenedAt { get; set; }

    /// <summary>Gets or sets who reopened the month.</summary>
    public Guid? ReopenedByUserId { get; set; }

    /// <summary>Gets or sets why the month was reopened.</summary>
    public string? ReopenReason { get; set; }

    /// <summary>Gets or sets how many times the month was reopened.</summary>
    public int ReopenCount { get; set; }

    /// <summary>Gets or sets the counts of the closing, as JSON.</summary>
    public string? Summary { get; set; }

    /// <summary>Gets a value indicating whether the month is closed.</summary>
    public bool IsClosed => string.Equals(Status, StatusClosed, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
