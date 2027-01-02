// <copyright file="InstallDefaultSurveyTemplatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Installs the stock rules the company does not have yet.
/// </summary>
public sealed record InstallDefaultSurveyTemplatesCommand : IRequest<SurveyDefaultsResultDto>;
