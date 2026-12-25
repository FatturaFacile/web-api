// <copyright file="CustomsConsolidationShareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>The part of the freight a dossier carries.</summary>
/// <param name="DossierId">The dossier.</param>
/// <param name="Share">The amount.</param>
public sealed record CustomsConsolidationShareDto(Guid DossierId, decimal Share);
