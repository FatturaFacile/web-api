// <copyright file="DeleteAdrUnCatalogEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Deletes a company catalogue entry.</summary>
public sealed record DeleteAdrUnCatalogEntryCommand : ICommand<Unit>, ITransactionalRequest
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }
}
