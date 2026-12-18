// <copyright file="RunWipRecognitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>Values the work in progress of a project, or of every open project when no project is named, at a period end.</summary>
public sealed record RunWipRecognitionCommand : ICommand<WipResultDto>, ITransactionalRequest
{
    /// <summary>Gets the project; null values every open project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets a value indicating whether the project was named in the body: an unknown one is then a field error, not a missing resource.</summary>
    public bool ProjectInBody { get; init; }

    /// <summary>Gets the period end.</summary>
    public Optional<DateOnly?> PeriodEndDate { get; init; }

    /// <summary>Gets the valuation method.</summary>
    public Optional<string?> ValuationMethod { get; init; }
}
