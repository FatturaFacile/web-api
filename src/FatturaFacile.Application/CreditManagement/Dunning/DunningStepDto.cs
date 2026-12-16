// <copyright file="DunningStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>A step of a dunning strategy.</summary>
public sealed record DunningStepDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position of the step, from 1.</summary>
    public int StepOrder { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the days after the due date the step becomes due.</summary>
    public int DaysAfterDue { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the key of the message template.</summary>
    public string? TemplateKey { get; init; }

    /// <summary>Gets the fee charged at the step.</summary>
    public decimal FeeAmount { get; init; }

    /// <summary>Gets a value indicating whether the step escalates the case.</summary>
    public bool Escalates { get; init; }
}
