// <copyright file="DecideChangeProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer approves or rejects a proposal.</summary>
/// <param name="Id">The proposal.</param>
/// <param name="Approve">Whether it is approved.</param>
/// <param name="Reason">The reason.</param>
public sealed record DecideChangeProposalCommand(Guid Id, bool Approve, string? Reason) : IRequest<ChangeProposalDto>;
