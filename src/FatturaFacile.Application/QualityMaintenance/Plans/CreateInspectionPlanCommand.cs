// <copyright file="CreateInspectionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Creates a draft inspection plan.</summary>
public sealed record CreateInspectionPlanCommand : InspectionPlanFields, ICommand<InspectionPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }
}
