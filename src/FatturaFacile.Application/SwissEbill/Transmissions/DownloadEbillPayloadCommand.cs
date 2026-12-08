// <copyright file="DownloadEbillPayloadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Reads the payload that was transmitted and records the download in the trail.
/// </summary>
/// <param name="TransmissionId">The transmission.</param>
public sealed record DownloadEbillPayloadCommand(Guid TransmissionId) : IRequest<EbillPayloadFile>;
