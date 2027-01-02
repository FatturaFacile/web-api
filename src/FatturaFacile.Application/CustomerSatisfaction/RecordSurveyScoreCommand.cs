// <copyright file="RecordSurveyScoreCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Records the score of a public link; a second score returns the stored answer.
/// </summary>
/// <param name="Token">The token.</param>
/// <param name="Score">The score.</param>
/// <param name="SubmittedVia">How it arrived.</param>
/// <param name="ClientIp">The address of the caller.</param>
/// <param name="UserAgent">The browser of the caller.</param>
public sealed record RecordSurveyScoreCommand(string Token, int? Score, string? SubmittedVia, string? ClientIp, string? UserAgent)
    : IRequest<SurveyScoreResult>;
