// <copyright file="CancelEbillTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Recalls an invoice the debtor has not approved yet.
/// </summary>
/// <param name="TransmissionId">The transmission.</param>
public sealed record CancelEbillTransmissionCommand(Guid TransmissionId) : IRequest<EbillTransmissionDto>;
