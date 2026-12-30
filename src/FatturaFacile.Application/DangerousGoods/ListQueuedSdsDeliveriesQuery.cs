// <copyright file="ListQueuedSdsDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the safety data sheets of the company that wait to be sent, oldest first.</summary>
public sealed record ListQueuedSdsDeliveriesQuery : IQuery<IReadOnlyList<Guid>>;
