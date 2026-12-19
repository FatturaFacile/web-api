// <copyright file="LmDeadlineAlertLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>How near a carry-over balance is to its expiry.</summary>
public static class LmDeadlineAlertLevels
{
    /// <summary>No alert.</summary>
    public const string None = "none";

    /// <summary>The deadline is approaching.</summary>
    public const string Warning = "warning";

    /// <summary>The deadline is close.</summary>
    public const string Critical = "critical";

    /// <summary>The deadline has passed.</summary>
    public const string Expired = "expired";
}
