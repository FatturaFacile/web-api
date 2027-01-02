// <copyright file="ProcessSurveyDispatchesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Sends the due invitations of the company.
/// </summary>
public sealed record ProcessSurveyDispatchesCommand : IRequest<SurveyProcessResultDto>;
