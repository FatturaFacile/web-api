// <copyright file="ListOwnProfileChangesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The change requests of the signed-in supplier.</summary>
/// <param name="Bearer">The session token.</param>
public sealed record ListOwnProfileChangesQuery(string? Bearer) : IRequest<IReadOnlyList<ProfileChangeDto>>;
