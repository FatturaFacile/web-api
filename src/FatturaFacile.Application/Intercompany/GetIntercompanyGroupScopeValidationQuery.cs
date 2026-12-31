// <copyright file="GetIntercompanyGroupScopeValidationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates the scope of a group for a fiscal period, before a run.
/// </summary>
/// <param name="GroupId">The group.</param>
/// <param name="FiscalPeriodId">The fiscal period of the group owner.</param>
public sealed record GetIntercompanyGroupScopeValidationQuery(Guid GroupId, Guid? FiscalPeriodId) : IRequest<IntercompanyScopeValidationDto>;
