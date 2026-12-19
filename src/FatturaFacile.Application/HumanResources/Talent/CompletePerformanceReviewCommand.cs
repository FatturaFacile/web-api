// <copyright file="CompletePerformanceReviewCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Completes a performance review, which unlocks it.</summary>
/// <param name="Id">The review.</param>
public sealed record CompletePerformanceReviewCommand(Guid Id) : ICommand<PerformanceReviewDto>, ITransactionalRequest;
