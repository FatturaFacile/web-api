// <copyright file="CreateJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Books a manual adjustment.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="Description">The description.</param>
/// <param name="Rationale">The reason.</param>
/// <param name="Lines">The lines.</param>
public sealed record CreateJournalCommand(Guid PerimeterId, string? Description, string? Rationale, IReadOnlyList<JournalLineInput>? Lines)
    : ICommand<JournalDto>, ITransactionalRequest;
