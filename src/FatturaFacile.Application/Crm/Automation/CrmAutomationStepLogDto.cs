// <copyright file="CrmAutomationStepLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>An executed step.</summary>
/// <param name="Id">The id.</param>
/// <param name="EnrollmentId">The enrolment.</param>
/// <param name="Position">The position of the step.</param>
/// <param name="StepType">The kind of the step.</param>
/// <param name="Status">The outcome.</param>
/// <param name="Message">The detail of the outcome.</param>
/// <param name="ExecutedAt">When it ran.</param>
public sealed record CrmAutomationStepLogDto(Guid Id, Guid EnrollmentId, int Position, string StepType, string Status, string? Message, DateTime ExecutedAt);
