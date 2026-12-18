// <copyright file="PunchRejectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>A punch that was refused.</summary>
/// <param name="ExternalId">The identifier of the punch for the reader.</param>
/// <param name="Reason">Why it was refused.</param>
public sealed record PunchRejectionDto(string ExternalId, string Reason);
