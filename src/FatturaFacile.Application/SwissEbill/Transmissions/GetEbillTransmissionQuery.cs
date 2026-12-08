// <copyright file="GetEbillTransmissionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// One transmission with its timeline.
/// </summary>
/// <param name="TransmissionId">The transmission.</param>
public sealed record GetEbillTransmissionQuery(Guid TransmissionId) : IRequest<EbillTransmissionDto>;
