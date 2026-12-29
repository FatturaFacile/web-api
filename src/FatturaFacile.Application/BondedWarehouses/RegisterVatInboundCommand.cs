// <copyright file="RegisterVatInboundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Adds a load row to the Art. 50-bis register; no VAT is due on it.
/// </summary>
/// <param name="AuthorizationId">The IVA warehouse.</param>
/// <param name="MovementType">The load type.</param>
/// <param name="MovementDate">The date.</param>
/// <param name="ProductId">The product.</param>
/// <param name="LotReference">The lot reference.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="BaseGoodsValue">The value of the goods.</param>
/// <param name="Notes">The notes.</param>
public sealed record RegisterVatInboundCommand(
    Guid? AuthorizationId,
    string? MovementType,
    DateOnly? MovementDate,
    Guid? ProductId,
    string? LotReference,
    decimal? Quantity,
    decimal? BaseGoodsValue,
    string? Notes) : IRequest<VatRegisterDto>, ITransactionalRequest;
