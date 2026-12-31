// <copyright file="GetDeliveryNoteAdrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Evaluates a delivery note and stores the snapshot.</summary>
public sealed record GetDeliveryNoteAdrCommand : ICommand<AdrEvaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the DeliveryNoteId value.</summary>
    public Guid DeliveryNoteId { get; init; }

    /// <summary>Gets the Language value.</summary>
    public string? Language { get; init; }
}
