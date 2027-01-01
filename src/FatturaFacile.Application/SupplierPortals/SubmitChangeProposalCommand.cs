// <copyright file="SubmitChangeProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier proposes changes to an order.</summary>
/// <param name="Token">The session token.</param>
/// <param name="OrderId">The order.</param>
/// <param name="Input">The proposal.</param>
/// <param name="Client">The caller.</param>
public sealed record SubmitChangeProposalCommand(string? Token, Guid OrderId, ChangeProposalInput Input, SupplierPortalClient? Client) : IRequest<ChangeProposalDto>;
