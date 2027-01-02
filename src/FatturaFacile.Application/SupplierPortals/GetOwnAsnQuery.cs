// <copyright file="GetOwnAsnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Reads one of the supplier's notices.
/// </summary>
/// <param name="Token">The portal session token.</param>
/// <param name="Id">The notice.</param>
public sealed record GetOwnAsnQuery(
    string? Token,
    Guid Id) : IRequest<AsnDto>;
