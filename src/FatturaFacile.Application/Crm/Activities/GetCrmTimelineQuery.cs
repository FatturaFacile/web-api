// <copyright file="GetCrmTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Reads the timeline of a record.</summary>
/// <param name="RelatedType">The related type.</param>
/// <param name="RelatedId">The related id.</param>
/// <param name="IncludeRelated">The include related.</param>
public sealed record GetCrmTimelineQuery(string? RelatedType, Guid? RelatedId, bool IncludeRelated) : IQuery<IReadOnlyList<CrmActivityDto>>;
