// <copyright file="AddAuditFindingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Raises a finding of a running audit; a major or minor one raises a non-conformity.</summary>
public sealed record AddAuditFindingCommand : ICommand<AuditFindingDto>, ITransactionalRequest
{
    /// <summary>Gets the audit.</summary>
    public Guid AuditId { get; init; }

    /// <summary>Gets the classification.</summary>
    public Optional<string?> Classification { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the checklist item.</summary>
    public Optional<Guid?> ChecklistItemId { get; init; }

    /// <summary>Gets the owner of the non-conformity.</summary>
    public Optional<Guid?> OwnerId { get; init; }
}
