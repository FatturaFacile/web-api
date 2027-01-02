// <copyright file="CancelOwnAsnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Cancels a notice not yet being received.
/// </summary>
/// <param name="Token">The portal session token.</param>
/// <param name="Id">The notice.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Client">The calling client.</param>
public sealed record CancelOwnAsnCommand(
    string? Token,
    Guid Id,
    string? Reason,
    SupplierPortalClient? Client) : IRequest<AsnDto>;
