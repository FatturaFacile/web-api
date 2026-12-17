// <copyright file="ReviseInspectionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Issues the next revision of an active plan, with the sent changes.</summary>
public sealed record ReviseInspectionPlanCommand : InspectionPlanFields, ICommand<InspectionPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the active revision.</summary>
    public Guid Id { get; init; }
}
