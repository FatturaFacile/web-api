// <copyright file="UpdateAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Changes the sent fields of a planned audit.</summary>
public sealed record UpdateAuditCommand : AuditFields, ICommand<AuditDto>, ITransactionalRequest
{
    /// <summary>Gets the audit.</summary>
    public Guid Id { get; init; }
}
