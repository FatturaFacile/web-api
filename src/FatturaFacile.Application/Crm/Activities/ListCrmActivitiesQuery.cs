// <copyright file="ListCrmActivitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Lists the activities.</summary>
/// <param name="Grid">The grid.</param>
/// <param name="Type">The type.</param>
/// <param name="Status">The status.</param>
/// <param name="AssignedUserId">The assigned user id.</param>
/// <param name="RelatedType">The related type.</param>
/// <param name="RelatedId">The related id.</param>
/// <param name="Overdue">The overdue.</param>
public sealed record ListCrmActivitiesQuery(GridRequest Grid, string? Type, string? Status, string? AssignedUserId, string? RelatedType, Guid? RelatedId, bool Overdue) : IQuery<GridResult<CrmActivityDto>>;
