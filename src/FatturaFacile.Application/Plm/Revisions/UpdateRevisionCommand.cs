// <copyright file="UpdateRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Changes a draft revision.</summary>
public sealed record UpdateRevisionCommand : RevisionFields, ICommand<RevisionDto>, ITransactionalRequest
{
    /// <summary>Gets the revision.</summary>
    public Guid Id { get; init; }
}
