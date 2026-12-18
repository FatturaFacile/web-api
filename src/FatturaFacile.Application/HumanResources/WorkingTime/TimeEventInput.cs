// <copyright file="TimeEventInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>What a new clock event says.</summary>
/// <param name="EventType">The kind.</param>
/// <param name="Source">The source.</param>
/// <param name="Note">The note.</param>
/// <param name="WorkLocation">The work location.</param>
/// <param name="WorkLocationNote">The note on the work location, kept only with a location.</param>
public sealed record TimeEventInput(string EventType, string Source, string? Note, string? WorkLocation, string? WorkLocationNote);
