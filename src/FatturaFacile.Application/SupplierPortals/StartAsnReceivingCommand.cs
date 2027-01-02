// <copyright file="StartAsnReceivingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Starts receiving a notice.
/// </summary>
/// <param name="Id">The notice.</param>
public sealed record StartAsnReceivingCommand(
    Guid Id) : IRequest<AsnDto>;
