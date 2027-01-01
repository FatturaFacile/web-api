// <copyright file="GetOriginStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads one declared origin.</summary>
/// <param name="Id">The id.</param>
public sealed record GetOriginStatusQuery(Guid Id) : IRequest<OriginStatusDto>;
