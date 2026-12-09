// <copyright file="AdventureParksModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// The access modules of the adventure parks.
/// </summary>
public static class AdventureParksModule
{
    /// <summary>Reading and the operations of the dressing desk.</summary>
    public const string Name = "adventure_parks";

    /// <summary>The configuration, the equipment register, the workshops and the school bookings, reserved to managers.</summary>
    public const string Manage = "adventure_parks_manage";

    /// <summary>The electronic invoice of a school trip, reserved to owners, administrators and accountants.</summary>
    public const string Invoice = "adventure_parks_invoice";
}
