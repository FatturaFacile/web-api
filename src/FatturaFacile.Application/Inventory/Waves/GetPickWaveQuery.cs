// <copyright file="GetPickWaveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Gets a picking wave with its pick lists and their lines.
/// </summary>
/// <param name="Id">The wave.</param>
public sealed record GetPickWaveQuery(Guid Id) : IQuery<PickWaveDto>;
