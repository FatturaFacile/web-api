// <copyright file="GetStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the consolidated statements.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record GetStatementsQuery(Guid PerimeterId) : IQuery<StatementsDto>;
