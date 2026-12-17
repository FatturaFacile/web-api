// <copyright file="GetOutputLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The GS1-128 label of the latest lot-tracked output receipt.</summary>
/// <param name="Id">The order.</param>
/// <param name="Format">svg (default) or png.</param>
public sealed record GetOutputLabelQuery(Guid Id, string? Format) : IQuery<OutputLabelDto>;
