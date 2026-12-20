// <copyright file="PreservationConnectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The outcome of a test of the connection to the conservator.</summary>
/// <param name="Ok">Whether the conservator answered.</param>
/// <param name="Message">What happened.</param>
/// <param name="Provider">The conservator that was tested.</param>
public sealed record PreservationConnectionDto(bool Ok, string Message, string Provider);
