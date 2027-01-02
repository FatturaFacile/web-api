// <copyright file="GetAsnReceivingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Reads the receiving data of a notice.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="Sscc">The only unit wanted.</param>
public sealed record GetAsnReceivingQuery(
    Guid Id,
    string? Sscc) : IRequest<ReceivingInfoDto>;
