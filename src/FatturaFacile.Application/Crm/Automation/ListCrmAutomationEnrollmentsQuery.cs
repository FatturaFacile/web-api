// <copyright file="ListCrmAutomationEnrollmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Lists the enrolments of a sequence, latest first.</summary>
/// <param name="SequenceId">The sequence.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListCrmAutomationEnrollmentsQuery(Guid SequenceId, string? Status = null) : IQuery<IReadOnlyList<CrmAutomationEnrollmentDto>>;
