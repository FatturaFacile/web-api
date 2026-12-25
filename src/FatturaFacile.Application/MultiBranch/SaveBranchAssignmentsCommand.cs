// <copyright file="SaveBranchAssignmentsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Replaces the branch assignments of a user.</summary>
/// <param name="UserId">The user.</param>
/// <param name="Assignments">The new assignments.</param>
public sealed record SaveBranchAssignmentsCommand(Guid UserId, IReadOnlyList<BranchAssignmentInput>? Assignments)
    : ICommand<IReadOnlyList<BranchAssignmentDto>>, ITransactionalRequest;
