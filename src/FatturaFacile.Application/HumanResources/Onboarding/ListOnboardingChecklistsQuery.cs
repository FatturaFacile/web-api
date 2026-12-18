// <copyright file="ListOnboardingChecklistsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Lists the onboarding checklists with their tasks, the newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">Only the checklists of this employee.</param>
public sealed record ListOnboardingChecklistsQuery(GridRequest Grid, Guid? EmployeeId) : IRequest<GridResult<OnboardingChecklistDto>>;
