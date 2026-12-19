// <copyright file="ListEligibleSwapPeersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the colleagues that could take a shift of the signed-in employee without breaking a blocking rule.</summary>
/// <param name="AssignmentId">The shift of the employee.</param>
public sealed record ListEligibleSwapPeersQuery(Guid AssignmentId) : IRequest<IReadOnlyList<RosterEligiblePeerDto>>;
