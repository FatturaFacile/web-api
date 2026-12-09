// <copyright file="WaiverLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// The waiver of the park.
/// </summary>
/// <param name="VersionId">The version of the legal text in force.</param>
/// <param name="Locales">The languages the waiver is offered in.</param>
public sealed record WaiverLookupDto(string VersionId, IReadOnlyList<string> Locales);
