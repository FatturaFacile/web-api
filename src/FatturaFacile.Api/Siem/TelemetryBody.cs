// <copyright file="TelemetryBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Siem;

namespace FatturaFacile.Api.Siem;

/// <summary>The body of an error report.</summary>
/// <param name="Errors">The errors.</param>
public sealed record TelemetryBody(IReadOnlyList<TelemetryEntry>? Errors);
