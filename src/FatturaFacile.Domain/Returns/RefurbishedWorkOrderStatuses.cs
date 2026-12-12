// <copyright file="RefurbishedWorkOrderStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of the reconditioning work order of a refurbished item (Laravel "RefurbishedItem::WorkOrderStatuses").
/// </summary>
public static class RefurbishedWorkOrderStatuses
{
    /// <summary>The unit waits to be reconditioned.</summary>
    public const string Pending = "pending_reconditioning";

    /// <summary>The unit is being reconditioned.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The unit is reconditioned.</summary>
    public const string Completed = "completed";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, InProgress, Completed];
}
