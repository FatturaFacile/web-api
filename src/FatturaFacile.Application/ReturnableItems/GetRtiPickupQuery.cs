// <copyright file="GetRtiPickupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One pickup request.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetRtiPickupQuery(Guid Id) : IQuery<RtiPickupDto>;
