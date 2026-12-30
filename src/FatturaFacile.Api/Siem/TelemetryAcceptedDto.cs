// <copyright file="TelemetryAcceptedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Siem;

/// <summary>The answer to an error report.</summary>
/// <param name="Accepted">The number of stored errors.</param>
public sealed record TelemetryAcceptedDto(int Accepted);
