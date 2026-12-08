// <copyright file="ReviseEbillTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Rebuilds the payload and sends the invoice of a rejected, failed or cancelled transmission again.
/// </summary>
/// <param name="TransmissionId">The previous transmission.</param>
public sealed record ReviseEbillTransmissionCommand(Guid TransmissionId) : IRequest<EbillTransmissionDto>;
