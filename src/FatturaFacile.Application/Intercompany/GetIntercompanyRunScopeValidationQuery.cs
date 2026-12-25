// <copyright file="GetIntercompanyRunScopeValidationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates the scope of the group of a run for the period of the run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GetIntercompanyRunScopeValidationQuery(Guid RunId) : IRequest<IntercompanyScopeValidationDto>;
