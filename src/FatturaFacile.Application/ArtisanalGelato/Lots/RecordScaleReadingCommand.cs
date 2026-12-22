// <copyright file="RecordScaleReadingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Records a weighing station scale reading (operator-entered or from a connected scale).
/// </summary>
public sealed record RecordScaleReadingCommand : IRequest<GelatoScaleReadingDto>
{
    /// <summary>Gets or initializes the optional weight in grams (when omitted, reads from <see cref="Services.IScalePort"/>).</summary>
    public Optional<decimal?> Grams { get; init; }

    /// <summary>Gets or initializes the optional production lot identifier.</summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>Gets or initializes the optional technical ingredient identifier.</summary>
    public Optional<Guid?> IngredientId { get; init; }

    /// <summary>Gets or initializes the optional scale device identifier.</summary>
    public Optional<string?> Device { get; init; }
}
