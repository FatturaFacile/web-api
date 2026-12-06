// <copyright file="BreachAuthorityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// A supervisory authority a breach notification is addressed to.
/// </summary>
/// <param name="Code">The authority code.</param>
/// <param name="Name">The authority name.</param>
/// <param name="LegalBasis">The legal basis of the notification.</param>
/// <param name="Channel">The channel the notification is filed through.</param>
/// <param name="MandatoryFields">The fields the notification must contain.</param>
public sealed record BreachAuthorityDto(string Code, string Name, string LegalBasis, string Channel, IReadOnlyList<string> MandatoryFields);
