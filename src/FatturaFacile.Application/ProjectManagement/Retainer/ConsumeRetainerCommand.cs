// <copyright file="ConsumeRetainerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Burns the approved billable hours of a project up to a date against its prepaid retainer.</summary>
public sealed record ConsumeRetainerCommand : ICommand<RetainerConsumptionDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the last day burned; today when not sent.</summary>
    public Optional<DateOnly?> UpToDate { get; init; }
}
