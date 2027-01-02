// <copyright file="EnrollCrmAutomationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Enrols exactly one contact or lead in a sequence.</summary>
public sealed record EnrollCrmAutomationCommand : ICommand<CrmAutomationEnrollmentDto>
{
    /// <summary>Gets the sequence.</summary>
    public Guid SequenceId { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the lead.</summary>
    public Guid? LeadId { get; init; }
}
