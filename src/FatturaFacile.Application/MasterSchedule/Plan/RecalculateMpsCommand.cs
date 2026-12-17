// <copyright file="RecalculateMpsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Recalculates a horizon.</summary>
/// <param name="HorizonId">The horizon.</param>
public sealed record RecalculateMpsCommand(Guid HorizonId) : ICommand<MpsRecalculationDto>, ITransactionalRequest;
