// <copyright file="UpdateInspectionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Changes a plan that was never used.</summary>
public sealed record UpdateInspectionPlanCommand : InspectionPlanFields, ICommand<InspectionPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }
}
