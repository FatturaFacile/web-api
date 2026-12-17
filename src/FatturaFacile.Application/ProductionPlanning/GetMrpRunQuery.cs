// <copyright file="GetMrpRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Reads a run with its planned orders and shortages.</summary>
/// <param name="Id">The run.</param>
public sealed record GetMrpRunQuery(Guid Id) : IQuery<MrpRunDto>;
