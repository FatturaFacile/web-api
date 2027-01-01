// <copyright file="GetRtiUnitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One serialized unit.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetRtiUnitQuery(Guid Id) : IQuery<RtiUnitDto>;
