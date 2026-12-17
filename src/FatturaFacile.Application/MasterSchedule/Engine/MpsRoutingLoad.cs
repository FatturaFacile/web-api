// <copyright file="MpsRoutingLoad.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>The hours of an item on a work centre.</summary>
/// <param name="WorkCenterId">The work centre.</param>
/// <param name="SetupHours">The setup hours of a receipt.</param>
/// <param name="RunHoursPerUnit">The run hours of a unit.</param>
public sealed record MpsRoutingLoad(Guid WorkCenterId, decimal SetupHours, decimal RunHoursPerUnit);
