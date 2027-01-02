// <copyright file="WithdrawChangeProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier takes a proposal back.</summary>
/// <param name="Token">The session token.</param>
/// <param name="Id">The proposal.</param>
/// <param name="Client">The caller.</param>
public sealed record WithdrawChangeProposalCommand(string? Token, Guid Id, SupplierPortalClient? Client) : IRequest<ChangeProposalDto>;
