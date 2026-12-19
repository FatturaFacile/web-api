// <copyright file="GetRecruitingConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets the careers page, retention and pipeline configuration of the company.</summary>
public sealed record GetRecruitingConfigurationQuery : IRequest<RecruitingConfigurationDto>;
