// <copyright file="SalesOrderAutoReservation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The outcome of a run that reserved stock for a sales order (table "sales_order_auto_reservations"): how many lines were covered
/// and how many fell short.
/// </summary>
/// <param name="salesOrderId">The sales order.</param>
/// <param name="warehouseId">The warehouse the stock was taken from.</param>
public sealed class SalesOrderAutoReservation(Guid salesOrderId, Guid warehouseId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a run that is waiting.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The status of a run that reserved every line in full.
    /// </summary>
    public const string Reserved = "reserved";

    /// <summary>
    /// The status of a run that reserved only part of the order.
    /// </summary>
    public const string Partial = "partial";

    /// <summary>
    /// The status of a run that reserved nothing.
    /// </summary>
    public const string Failed = "failed";

    /// <summary>
    /// The statuses a run can have.
    /// </summary>
    public static readonly IReadOnlyList<string> Statuses = [Pending, Reserved, Partial, Failed];

    private SalesOrderAutoReservation()
        : this(Guid.Empty, Guid.Empty)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning company, if any.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the sales order.
    /// </summary>
    public Guid SalesOrderId { get; } = salesOrderId;

    /// <summary>
    /// Gets the warehouse the stock was taken from.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Pending;

    /// <summary>
    /// Gets the number of lines that were covered in full.
    /// </summary>
    public int ReservedLines { get; private set; }

    /// <summary>
    /// Gets the number of lines that were not covered in full.
    /// </summary>
    public int ShortLines { get; private set; }

    /// <summary>
    /// Gets the quantity that could not be reserved.
    /// </summary>
    public decimal ShortQuantity { get; private set; }

    /// <summary>
    /// Gets the lines of the run as JSON text.
    /// </summary>
    public string LinesJson { get; private set; } = "[]";

    /// <summary>
    /// Gets why the run failed, if it did.
    /// </summary>
    public string? FailureReason { get; private set; }

    /// <summary>
    /// Gets how many times the run was tried.
    /// </summary>
    public int Attempts { get; private set; }

    /// <summary>
    /// Gets when the run was processed, if it was.
    /// </summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records the outcome of the run.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="reservedLines">The lines covered in full.</param>
    /// <param name="shortLines">The lines not covered in full.</param>
    /// <param name="shortQuantity">The quantity that could not be reserved.</param>
    /// <param name="linesJson">The lines as JSON text.</param>
    /// <param name="failureReason">Why the run failed, if it did.</param>
    /// <param name="processedAt">When the run was processed (UTC).</param>
    public void Complete(string status, int reservedLines, int shortLines, decimal shortQuantity, string linesJson, string? failureReason, DateTime processedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        ArgumentNullException.ThrowIfNull(linesJson);
        Status = status;
        ReservedLines = reservedLines;
        ShortLines = shortLines;
        ShortQuantity = shortQuantity;
        LinesJson = linesJson;
        FailureReason = failureReason;
        ProcessedAt = processedAt;
        Attempts++;
    }
}
