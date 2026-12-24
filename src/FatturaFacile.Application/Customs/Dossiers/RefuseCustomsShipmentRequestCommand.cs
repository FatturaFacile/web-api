// <copyright file="RefuseCustomsShipmentRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Refuses a pending shipment request.</summary>
/// <param name="Id">The request.</param>
public sealed record RefuseCustomsShipmentRequestCommand(Guid Id) : ICommand<CustomsShipmentRequestDto>, ITransactionalRequest;
