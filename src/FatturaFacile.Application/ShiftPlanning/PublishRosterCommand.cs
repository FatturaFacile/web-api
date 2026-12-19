// <copyright file="PublishRosterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Publishes a draft roster after every assigned shift has been checked once more.</summary>
/// <param name="PeriodId">The roster period.</param>
public sealed record PublishRosterCommand(Guid PeriodId) : ICommand<RosterPublishResultDto>, ITransactionalRequest;
