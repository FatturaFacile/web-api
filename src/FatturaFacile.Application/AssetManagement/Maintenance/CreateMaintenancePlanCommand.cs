// <copyright file="CreateMaintenancePlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Creates a maintenance plan.</summary>
public sealed record CreateMaintenancePlanCommand : PlanFields, ICommand<MaintenancePlanDto>, ITransactionalRequest;
