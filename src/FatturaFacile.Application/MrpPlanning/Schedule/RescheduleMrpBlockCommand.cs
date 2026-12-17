// <copyright file="RescheduleMrpBlockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Moves a schedule block.</summary>
/// <param name="BlockId">The block.</param>
/// <param name="StartDate">The new first day.</param>
/// <param name="EndDate">The new last day.</param>
/// <param name="WorkCenterId">The new work center.</param>
public sealed record RescheduleMrpBlockCommand(Guid BlockId, DateOnly? StartDate, DateOnly? EndDate, Guid? WorkCenterId) : ICommand<MrpRescheduleDto>, ITransactionalRequest;
