// <copyright file="AddQualityEightDActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Adds a containment (D3), corrective (D5) or preventive (D7) task.</summary>
/// <param name="Id">The investigation.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Description">The description.</param>
/// <param name="AssigneeId">The assignee.</param>
/// <param name="DueDate">The due date.</param>
public sealed record AddQualityEightDActionCommand(Guid Id, Optional<string?> Kind, Optional<string?> Description, Optional<Guid?> AssigneeId, Optional<DateOnly?> DueDate) : ICommand<QualityEightDDto>, ITransactionalRequest;
