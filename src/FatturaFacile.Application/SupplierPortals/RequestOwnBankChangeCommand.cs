// <copyright file="RequestOwnBankChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The signed-in supplier asks for a bank detail change.</summary>
/// <param name="Bearer">The session token.</param>
/// <param name="Input">The data.</param>
/// <param name="Client">The origin of the request.</param>
public sealed record RequestOwnBankChangeCommand(string? Bearer, SupplierBankChangeInput Input, SupplierPortalClient? Client) : IRequest<OwnBankChangeDto>;
