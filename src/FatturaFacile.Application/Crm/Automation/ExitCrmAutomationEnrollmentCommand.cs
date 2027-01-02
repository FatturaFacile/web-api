// <copyright file="ExitCrmAutomationEnrollmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Takes an active enrolment out of its sequence by hand.</summary>
/// <param name="Id">The enrolment.</param>
public sealed record ExitCrmAutomationEnrollmentCommand(Guid Id) : ICommand<CrmAutomationEnrollmentDto>;
