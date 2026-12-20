// <copyright file="ListDisposalProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the disposal proposals, the newest first.</summary>
/// <param name="Status">Only proposals in this state: pending, approved, rejected or executed.</param>
public sealed record ListDisposalProposalsQuery(string? Status) : IRequest<IReadOnlyList<DisposalProposalDto>>;
