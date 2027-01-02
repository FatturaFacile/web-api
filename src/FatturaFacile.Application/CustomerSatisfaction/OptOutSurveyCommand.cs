// <copyright file="OptOutSurveyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Stops every survey to the customer of a public link.
/// </summary>
/// <param name="Token">The token.</param>
public sealed record OptOutSurveyCommand(string Token) : IRequest<bool>;
