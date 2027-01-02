// <copyright file="ListCrmAutomationStepLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Lists the executed steps of an enrolment, oldest first.</summary>
/// <param name="EnrollmentId">The enrolment.</param>
public sealed record ListCrmAutomationStepLogsQuery(Guid EnrollmentId) : IQuery<IReadOnlyList<CrmAutomationStepLogDto>>;
