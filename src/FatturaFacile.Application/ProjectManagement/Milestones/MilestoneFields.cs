// <copyright file="MilestoneFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>The fields a milestone can be created and changed with.</summary>
public abstract record MilestoneFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the date.</summary>
    public Optional<DateOnly?> MilestoneDate { get; init; }

    /// <summary>Gets the phase.</summary>
    public Optional<Guid?> PhaseId { get; init; }

    /// <summary>Gets the billed amount.</summary>
    public Optional<decimal?> BillingAmount { get; init; }

    /// <summary>Gets the billed percentage.</summary>
    public Optional<decimal?> BillingPercentage { get; init; }
}
