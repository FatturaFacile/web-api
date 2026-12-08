// <copyright file="RetryEbillTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Sends a technically failed transmission again, with the same payload and key.
/// </summary>
/// <param name="TransmissionId">The transmission.</param>
public sealed record RetryEbillTransmissionCommand(Guid TransmissionId) : IRequest<EbillTransmissionDto>;
