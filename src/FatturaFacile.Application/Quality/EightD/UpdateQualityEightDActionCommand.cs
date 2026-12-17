// <copyright file="UpdateQualityEightDActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Changes a pending task: owner, due date or status.</summary>
/// <param name="Id">The investigation.</param>
/// <param name="ActionId">The task.</param>
/// <param name="Description">The description.</param>
/// <param name="AssigneeId">The assignee.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Status">The status.</param>
/// <param name="EvidenceNotes">The evidence of completion.</param>
public sealed record UpdateQualityEightDActionCommand(Guid Id, Guid ActionId, Optional<string?> Description, Optional<Guid?> AssigneeId, Optional<DateOnly?> DueDate, Optional<string?> Status, Optional<string?> EvidenceNotes) : ICommand<QualityEightDDto>, ITransactionalRequest;
