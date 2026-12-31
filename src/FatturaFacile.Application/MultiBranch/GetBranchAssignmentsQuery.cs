// <copyright file="GetBranchAssignmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Gets the branch assignments of a user.</summary>
/// <param name="UserId">The user.</param>
public sealed record GetBranchAssignmentsQuery(Guid UserId) : IQuery<IReadOnlyList<BranchAssignmentDto>>;
