// <copyright file="GetConsolidationValidationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Runs the pre-run checks.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record GetConsolidationValidationQuery(Guid PerimeterId)
    : IQuery<ConsolidationValidationDto>;
