// <copyright file="GetPickNextStopQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Gets the next pending stop of a pick list.
/// </summary>
/// <param name="Id">The pick list.</param>
public sealed record GetPickNextStopQuery(Guid Id) : IQuery<PickNextStopDto>;
