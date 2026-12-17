// <copyright file="UpdateSpcCharacteristicCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Changes an SPC characteristic.</summary>
public sealed record UpdateSpcCharacteristicCommand : SpcCharacteristicFields, ICommand<SpcCharacteristicDto>, ITransactionalRequest
{
    /// <summary>Gets the characteristic.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the status; archived stops new samples.</summary>
    public Optional<string?> Status { get; init; }
}
