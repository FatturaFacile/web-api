// <copyright file="GetWarrantyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Gets a warranty with its validity today ("GET /api/v1/returns/warranties/{id}").
/// </summary>
/// <param name="Id">The warranty.</param>
public sealed record GetWarrantyQuery(Guid Id) : IQuery<WarrantyDto>;
