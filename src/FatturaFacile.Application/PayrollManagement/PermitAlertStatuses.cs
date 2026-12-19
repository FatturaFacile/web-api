// <copyright file="PermitAlertStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The states of a permit alert.</summary>
public static class PermitAlertStatuses
{
    /// <summary>The permit is no longer valid.</summary>
    public const string Expired = "expired";

    /// <summary>The permit ends inside the warning window.</summary>
    public const string Expiring = "expiring";
}
