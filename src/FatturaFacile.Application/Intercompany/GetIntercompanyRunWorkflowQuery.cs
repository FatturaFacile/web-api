// <copyright file="GetIntercompanyRunWorkflowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the workflow of a consolidation run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GetIntercompanyRunWorkflowQuery(Guid RunId) : IRequest<IntercompanyRunWorkflowDto>;
