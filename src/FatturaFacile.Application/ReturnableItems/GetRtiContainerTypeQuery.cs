// <copyright file="GetRtiContainerTypeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One container type.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetRtiContainerTypeQuery(Guid Id) : IQuery<RtiContainerTypeDto>;
