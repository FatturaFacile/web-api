// <copyright file="DunningPlanStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The statuses of a payment plan.</summary>
public static class DunningPlanStatuses
{
    /// <summary>In force: dunning is suspended.</summary>
    public const string Active = "active";

    /// <summary>Repaid in full.</summary>
    public const string Completed = "completed";

    /// <summary>The customer did not keep to the plan.</summary>
    public const string Defaulted = "defaulted";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";
}
