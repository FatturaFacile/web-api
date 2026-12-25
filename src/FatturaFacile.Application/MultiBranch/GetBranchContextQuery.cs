// <copyright file="GetBranchContextQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Gets the branches the signed-in user may work in.</summary>
/// <param name="ActiveBranch">The "X-Active-Branch-Id" header, when sent.</param>
public sealed record GetBranchContextQuery(string? ActiveBranch) : IQuery<BranchContextDto>;
