// <copyright file="SubmitOwnAsnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Sends a draft notice to the buyer.
/// </summary>
/// <param name="Token">The portal session token.</param>
/// <param name="Id">The notice.</param>
/// <param name="Client">The calling client.</param>
public sealed record SubmitOwnAsnCommand(
    string? Token,
    Guid Id,
    SupplierPortalClient? Client) : IRequest<AsnDto>;
