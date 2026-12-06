// <copyright file="IAlertFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// The writable fields of an alert (Laravel "StoreAlertRequest"); an absent field is left unchanged.
/// </summary>
public interface IAlertFields
{
    /// <summary>
    /// Gets the title (required on creation, at most 255 characters).
    /// </summary>
    public Optional<string?> Title { get; }

    /// <summary>
    /// Gets the message (nullable, at most 2000 characters).
    /// </summary>
    public Optional<string?> Message { get; }

    /// <summary>
    /// Gets the severity: "info", "warning" or "critical".
    /// </summary>
    public Optional<string?> Severity { get; }

    /// <summary>
    /// Gets the target alias ("contact", "invoice", "quote", "sales_order", "delivery_note"); required with the target identifier.
    /// </summary>
    public Optional<string?> AlertableType { get; }

    /// <summary>
    /// Gets the target identifier; required with the target alias.
    /// </summary>
    public Optional<Guid?> AlertableId { get; }

    /// <summary>
    /// Gets the start of the validity window.
    /// </summary>
    public Optional<DateTime?> StartsAt { get; }

    /// <summary>
    /// Gets the end of the validity window; it must follow the start.
    /// </summary>
    public Optional<DateTime?> EndsAt { get; }

    /// <summary>
    /// Gets a value indicating whether the alert is enabled.
    /// </summary>
    public Optional<bool?> IsActive { get; }
}
