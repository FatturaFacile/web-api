// <copyright file="ListAdrVehiclesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the vehicle profiles.</summary>
public sealed record ListAdrVehiclesQuery : IQuery<IReadOnlyList<AdrVehicleProfileDto>>;
