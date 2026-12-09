// <copyright file="GetClassroomDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// The dashboard of a cohort, for its teacher and the owners and administrators of the tenant.
/// </summary>
/// <param name="CohortId">The cohort.</param>
public sealed record GetClassroomDashboardQuery(Guid CohortId) : IQuery<ClassroomDashboardDto>;
