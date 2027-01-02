// <copyright file="DeleteSurveyTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Deletes a survey rule; its invitations and answers are kept.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteSurveyTemplateCommand(Guid Id) : IRequest<bool>;
