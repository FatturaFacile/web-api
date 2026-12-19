// <copyright file="GetOffboardingChecklistQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Gets an offboarding checklist with its tasks.</summary>
/// <param name="Id">The checklist.</param>
public sealed record GetOffboardingChecklistQuery(Guid Id) : IRequest<OffboardingChecklistDto>;
