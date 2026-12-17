// <copyright file="ActivateInspectionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Makes a draft the revision used by inspections.</summary>
/// <param name="Id">The plan.</param>
public sealed record ActivateInspectionPlanCommand(Guid Id) : ICommand<InspectionPlanDto>, ITransactionalRequest;
