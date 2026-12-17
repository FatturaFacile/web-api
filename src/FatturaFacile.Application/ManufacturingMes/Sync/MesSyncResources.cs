// <copyright file="MesSyncResources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>The resources the MES Core pulls.</summary>
public static class MesSyncResources
{
    /// <summary>The machines.</summary>
    public const string Machines = "machines";

    /// <summary>The operations of released orders.</summary>
    public const string WorkOrders = "work-orders";

    /// <summary>The shifts of the work centers.</summary>
    public const string ShiftCalendars = "shift-calendars";

    /// <summary>The suspension and defect reasons.</summary>
    public const string ReasonCodes = "reason-codes";
}
