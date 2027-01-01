// <copyright file="ReviewProfileChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Approves or rejects a change request.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Approve">Whether approved.</param>
/// <param name="Reason">The rejection reason.</param>
public sealed record ReviewProfileChangeCommand(Guid Id, bool Approve, string? Reason) : IRequest<ProfileChangeDto>;
