// <copyright file="MesSyncRevisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>An entity and its revision.</summary>
/// <param name="Id">The entity.</param>
/// <param name="Revision">The revision.</param>
public sealed record MesSyncRevisionDto(Guid Id, long Revision);
