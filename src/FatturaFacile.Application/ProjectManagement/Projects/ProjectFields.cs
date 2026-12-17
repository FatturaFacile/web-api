// <copyright file="ProjectFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>The master data a project can be opened and changed with.</summary>
public abstract record ProjectFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the planned start.</summary>
    public Optional<DateOnly?> PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public Optional<DateOnly?> PlannedEndDate { get; init; }

    /// <summary>Gets the contract value.</summary>
    public Optional<decimal?> ContractValue { get; init; }

    /// <summary>Gets the project manager.</summary>
    public Optional<Guid?> ProjectManagerUserId { get; init; }

    /// <summary>Gets the billing method.</summary>
    public Optional<string?> BillingMethod { get; init; }

    /// <summary>Gets the revenue recognition method.</summary>
    public Optional<string?> RevenueRecognitionMethod { get; init; }

    /// <summary>Gets the CUP code.</summary>
    public Optional<string?> CupCode { get; init; }

    /// <summary>Gets the CIG code.</summary>
    public Optional<string?> CigCode { get; init; }

    /// <summary>Gets the FatturaPA block of the codes.</summary>
    public Optional<string?> SdiReferenceBlock { get; init; }

    /// <summary>Gets the industry.</summary>
    public Optional<string?> SectorType { get; init; }

    /// <summary>Gets the working-day flags.</summary>
    public Optional<string?> WorkingDaysMask { get; init; }

    /// <summary>Gets the non working dates.</summary>
    public Optional<IReadOnlyList<string>?> NonWorkingDates { get; init; }

    /// <summary>Gets the automatic scheduling flag.</summary>
    public Optional<bool?> AutoSchedule { get; init; }

    /// <summary>Gets the target margin.</summary>
    public Optional<decimal?> TargetMarginPercent { get; init; }
}
