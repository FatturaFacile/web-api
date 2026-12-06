// <copyright file="PurchaseRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// An internal purchase request (table "purchase_requests"). The purchasing API only lists them: they are written by the
/// procurement module.
/// </summary>
/// <param name="userId">The requesting user.</param>
/// <param name="requestNumber">The request number.</param>
/// <param name="requestedDate">The date of the request.</param>
public sealed class PurchaseRequest(Guid userId, string requestNumber, DateOnly requestedDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a request nobody has decided on.
    /// </summary>
    public const string PendingStatus = "pending";

    /// <summary>
    /// The maximum length of the short text columns.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the requesting user.
    /// </summary>
    public Guid UserId { get; } = userId;

    /// <summary>
    /// Gets the request number.
    /// </summary>
    public string RequestNumber { get; } = CatalogText.Required(requestNumber, ShortTextMaxLength, nameof(requestNumber));

    /// <summary>
    /// Gets the requesting department.
    /// </summary>
    public string? Department { get; private set; }

    /// <summary>
    /// Gets the status of the request.
    /// </summary>
    public string Status { get; private set; } = PendingStatus;

    /// <summary>
    /// Gets the estimated total of the request.
    /// </summary>
    public decimal TotalEstimated { get; private set; }

    /// <summary>
    /// Gets the date of the request.
    /// </summary>
    public DateOnly RequestedDate { get; } = requestedDate;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the request.
    /// </summary>
    /// <param name="department">The department, or <see langword="null"/>.</param>
    /// <param name="status">The status.</param>
    /// <param name="totalEstimated">The estimated total (not negative).</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The estimated total is negative.</exception>
    public void Describe(string? department, string status, decimal totalEstimated, string? notes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalEstimated);
        Department = CatalogText.Optional(department, ShortTextMaxLength, nameof(department));
        Status = CatalogText.Required(status, ShortTextMaxLength, nameof(status));
        TotalEstimated = totalEstimated;
        Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));
    }
}
