// <copyright file="VarroaCountCreatedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The confirmation of a recorded mite drop count.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="MitesPerDay">The mites per day.</param>
public sealed record VarroaCountCreatedDto(
    Guid Id,
    decimal MitesPerDay);
