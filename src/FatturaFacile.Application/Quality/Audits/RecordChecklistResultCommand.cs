// <copyright file="RecordChecklistResultCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Records the result of a checklist item of a running audit; no notes keeps the stored ones.</summary>
/// <param name="AuditId">The audit.</param>
/// <param name="ItemId">The item.</param>
/// <param name="Result">The result.</param>
/// <param name="Notes">The notes.</param>
public sealed record RecordChecklistResultCommand(Guid AuditId, Guid ItemId, Optional<string?> Result, Optional<string?> Notes) : ICommand<AuditChecklistItemDto>, ITransactionalRequest;
