// <copyright file="DeliveryProofDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>A delivered document with the proof of what happened to it.</summary>
/// <param name="Delivery">The document.</param>
/// <param name="AccessLogs">What happened, newest first.</param>
public sealed record DeliveryProofDto(DocumentDeliveryDto Delivery, IReadOnlyList<DocumentAccessLogDto> AccessLogs);
