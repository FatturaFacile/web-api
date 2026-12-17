// <copyright file="CompleteContainmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Records that the immediate containment was carried out.</summary>
public sealed record CompleteContainmentCommand : ICommand<NonconformityDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }
}
