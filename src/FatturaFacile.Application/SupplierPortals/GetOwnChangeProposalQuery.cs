// <copyright file="GetOwnChangeProposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A change proposal of the supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="Id">The proposal.</param>
public sealed record GetOwnChangeProposalQuery(string? Token, Guid Id) : IRequest<ChangeProposalDto>;
