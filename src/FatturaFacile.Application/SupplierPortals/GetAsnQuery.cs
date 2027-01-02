// <copyright file="GetAsnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Reads an incoming notice.
/// </summary>
/// <param name="Id">The notice.</param>
public sealed record GetAsnQuery(
    Guid Id) : IRequest<AsnDto>;
