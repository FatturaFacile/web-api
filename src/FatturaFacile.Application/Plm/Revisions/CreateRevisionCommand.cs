// <copyright file="CreateRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Creates a draft revision of an item.</summary>
public sealed record CreateRevisionCommand : RevisionFields, ICommand<RevisionDto>, ITransactionalRequest
{
    /// <summary>Gets the item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }
}
