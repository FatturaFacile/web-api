// <copyright file="GetBranchProfitAndLossQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The profit and loss by branch.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="BranchIds">The branches to compare; <see langword="null"/> for all the visible ones.</param>
public sealed record GetBranchProfitAndLossQuery(DateOnly? From, DateOnly? To, IReadOnlyList<Guid>? BranchIds) : IQuery<BranchProfitAndLossDto>;
