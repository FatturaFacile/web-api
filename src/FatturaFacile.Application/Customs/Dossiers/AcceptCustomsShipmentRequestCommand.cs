// <copyright file="AcceptCustomsShipmentRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Turns a pending shipment request into a dossier.</summary>
public sealed record AcceptCustomsShipmentRequestCommand : ICommand<CustomsDossierDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the currency of the dossier.</summary>
    public Optional<string?> Currency { get; init; }
}
