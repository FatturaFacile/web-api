// <copyright file="CreateQmcPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Creates a maintenance plan.</summary>
public sealed record CreateQmcPlanCommand : QmcPlanFields, ICommand<QmcMaintenancePlanDto>, ITransactionalRequest;
