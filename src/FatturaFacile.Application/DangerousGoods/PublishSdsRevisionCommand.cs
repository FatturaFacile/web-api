// <copyright file="PublishSdsRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Publishes a draft revision, supersedes the previous one and sends it to the customers who bought the product.</summary>
public sealed record PublishSdsRevisionCommand : ICommand<SdsRevisionDto>, ITransactionalRequest
{
    /// <summary>Gets the RevisionId value.</summary>
    public Guid RevisionId { get; init; }

    /// <summary>Gets a value indicating whether the Confirm value.</summary>
    public bool Confirm { get; init; }
}
