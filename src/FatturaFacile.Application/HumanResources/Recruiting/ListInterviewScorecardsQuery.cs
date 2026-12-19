// <copyright file="ListInterviewScorecardsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the interview scorecards of a candidate application, oldest first.</summary>
/// <param name="ApplicationId">The application.</param>
public sealed record ListInterviewScorecardsQuery(Guid ApplicationId) : IRequest<IReadOnlyList<InterviewScorecardDto>>;
