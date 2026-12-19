// <copyright file="ListOffboardingTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Onboarding;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Lists the offboarding templates by name.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListOffboardingTemplatesQuery(GridRequest Grid) : IRequest<GridResult<OnboardingTemplateDto>>;
