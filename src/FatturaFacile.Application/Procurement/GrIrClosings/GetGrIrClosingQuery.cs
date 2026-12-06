// <copyright file="GetGrIrClosingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Gets a GR/IR closing with its lines.
/// </summary>
/// <param name="Id">The closing.</param>
public sealed record GetGrIrClosingQuery(Guid Id) : IQuery<GrIrClosingRunDto>;
