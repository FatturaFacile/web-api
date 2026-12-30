// <copyright file="ListIntercompanyManualAdjustmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the manual adjustments of a run, the voided ones included.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record ListIntercompanyManualAdjustmentsQuery(Guid RunId) : IRequest<IReadOnlyList<IntercompanyManualAdjustmentDto>>;
