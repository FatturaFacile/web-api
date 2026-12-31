// <copyright file="CamtMovementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>The states of a movement; only booked movements belong in totals.</summary>
public static class CamtMovementStatuses
{
    /// <summary>Booked on the account.</summary>
    public const string Booked = "booked";

    /// <summary>Announced but not booked yet.</summary>
    public const string Pending = "pending";

    /// <summary>For information only.</summary>
    public const string Info = "info";
}
