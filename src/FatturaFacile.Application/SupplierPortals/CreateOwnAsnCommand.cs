// <copyright file="CreateOwnAsnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Creates a draft notice on an order of the supplier.
/// </summary>
/// <param name="Token">The portal session token.</param>
/// <param name="Input">The content.</param>
/// <param name="Client">The calling client.</param>
public sealed record CreateOwnAsnCommand(
    string? Token,
    AsnInput Input,
    SupplierPortalClient? Client) : IRequest<AsnDto>;
