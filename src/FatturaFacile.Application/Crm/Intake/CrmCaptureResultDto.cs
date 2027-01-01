// <copyright file="CrmCaptureResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>The answer to a lead delivery of a source.</summary>
/// <param name="LeadId">The lead.</param>
/// <param name="Status">"created", "merged" or "duplicate_ignored".</param>
/// <param name="Score">The score.</param>
/// <param name="Rating">The rating.</param>
/// <param name="AssignedUserId">The representative.</param>
public sealed record CrmCaptureResultDto(Guid LeadId, string Status, int Score, string Rating, Guid? AssignedUserId);
