// <copyright file="UpdateQualityEightDCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Changes the content of the disciplines of an open 8D investigation.</summary>
public sealed record UpdateQualityEightDCommand : QualityEightDContent, ICommand<QualityEightDDto>, ITransactionalRequest
{
    /// <summary>Gets the investigation.</summary>
    public Guid Id { get; init; }
}
