// <copyright file="CreateCapaActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Raises a corrective or preventive action.</summary>
public sealed record CreateCapaActionCommand : CapaFields, ICommand<CapaActionDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity, if any.</summary>
    public Optional<Guid?> NonconformityId { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> Type { get; init; }
}
