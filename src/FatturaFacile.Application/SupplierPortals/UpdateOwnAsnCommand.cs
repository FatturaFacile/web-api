// <copyright file="UpdateOwnAsnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Replaces the content of a draft notice.
/// </summary>
/// <param name="Token">The portal session token.</param>
/// <param name="Id">The notice.</param>
/// <param name="Input">The content.</param>
/// <param name="Client">The calling client.</param>
public sealed record UpdateOwnAsnCommand(
    string? Token,
    Guid Id,
    AsnInput Input,
    SupplierPortalClient? Client) : IRequest<AsnDto>;
