// <copyright file="RosterSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The staff, templates and roster periods seeded for the shift planning tests.</summary>
/// <param name="Tenant">The company.</param>
/// <param name="Ada">The employee linked to the owner.</param>
/// <param name="Bob">The employee linked to the member; holds the Cook position.</param>
/// <param name="Cleo">An employee without a user.</param>
/// <param name="Dan">An employee without a contract.</param>
/// <param name="Cook">The position used as a skill.</param>
/// <param name="Early">The template 06:00-14:00.</param>
/// <param name="Late">The template 14:00-22:00.</param>
/// <param name="Night">The template 22:00-06:00.</param>
/// <param name="Old">An inactive template.</param>
/// <param name="Draft">The draft Swiss roster of the week of the 3rd of March 2098.</param>
/// <param name="Published">The published Swiss roster of the following week.</param>
/// <param name="Locked">The locked Swiss roster of the week after.</param>
/// <param name="Past">The published Swiss roster of January 2020.</param>
/// <param name="Italy">The draft Italian roster of the draft week.</param>
public sealed record RosterSeed(
    Guid Tenant,
    Guid Ada,
    Guid Bob,
    Guid Cleo,
    Guid Dan,
    Guid Cook,
    Guid Early,
    Guid Late,
    Guid Night,
    Guid Old,
    Guid Draft,
    Guid Published,
    Guid Locked,
    Guid Past,
    Guid Italy);
