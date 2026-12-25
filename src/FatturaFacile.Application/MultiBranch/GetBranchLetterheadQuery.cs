// <copyright file="GetBranchLetterheadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Gets the letterhead of a branch.</summary>
/// <param name="Id">The branch.</param>
public sealed record GetBranchLetterheadQuery(Guid Id) : IQuery<BranchLetterheadDto>;
