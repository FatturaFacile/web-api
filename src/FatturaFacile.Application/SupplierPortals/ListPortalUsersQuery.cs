// <copyright file="ListPortalUsersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The portal users of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record ListPortalUsersQuery(Guid SupplierId) : IRequest<IReadOnlyList<PortalUserDto>>;
