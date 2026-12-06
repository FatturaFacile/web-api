// <copyright file="GetDropshipmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Reads a dropshipment with its virtual stock movements.
/// </summary>
/// <param name="Id">The dropshipment.</param>
public sealed record GetDropshipmentQuery(Guid Id) : IQuery<DropshipmentDto>;
