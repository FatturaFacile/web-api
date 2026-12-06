// <copyright file="AlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// An alert as exposed by the API: the stored attributes without "deleted_at" (Laravel "CatalogResource").
/// </summary>
public sealed record AlertDto
{
    /// <summary>
    /// Gets the alert identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; init; }

    /// <summary>
    /// Gets the stored polymorphic type of the target, or <see langword="null"/> for a global alert.
    /// </summary>
    public string? AlertableType { get; init; }

    /// <summary>
    /// Gets the target identifier, or <see langword="null"/> for a global alert.
    /// </summary>
    public Guid? AlertableId { get; init; }

    /// <summary>
    /// Gets the user who created the alert.
    /// </summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the message, when any.
    /// </summary>
    public string? Message { get; init; }

    /// <summary>
    /// Gets the severity: "info", "warning" or "critical".
    /// </summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>
    /// Gets the start of the validity window, when limited.
    /// </summary>
    public DateTime? StartsAt { get; init; }

    /// <summary>
    /// Gets the end of the validity window, when limited.
    /// </summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>
    /// Gets a value indicating whether the alert is enabled.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets the creation time.
    /// </summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>
    /// Gets the last update time.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}
