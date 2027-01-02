// <copyright file="GetChangeProposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A change proposal.</summary>
/// <param name="Id">The proposal.</param>
public sealed record GetChangeProposalQuery(Guid Id) : IRequest<ChangeProposalDto>;
