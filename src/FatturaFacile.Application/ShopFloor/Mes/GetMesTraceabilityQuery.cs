// <copyright file="GetMesTraceabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The traceability of a phase.</summary>
/// <param name="Id">The phase.</param>
public sealed record GetMesTraceabilityQuery(Guid Id) : IQuery<MesTraceabilityDto>;
