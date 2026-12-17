// <copyright file="CreateAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Plans an audit with its checklist.</summary>
public sealed record CreateAuditCommand : AuditFields, ICommand<AuditDto>, ITransactionalRequest
{
    /// <summary>Gets the requirements.</summary>
    public Optional<IReadOnlyList<AuditChecklistLine>?> Checklist { get; init; }
}
