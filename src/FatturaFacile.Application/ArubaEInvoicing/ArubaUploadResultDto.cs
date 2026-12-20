// <copyright file="ArubaUploadResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the upload of an invoice file: a transmission, or the result of the checks of a dry run.</summary>
/// <param name="Preflight">The checks of the file.</param>
/// <param name="Transmission">The transmission that was created; <see langword="null"/> for a dry run.</param>
public sealed record ArubaUploadResultDto(ArubaPreflightDto Preflight, ArubaTransmissionDto? Transmission);
