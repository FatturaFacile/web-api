// <copyright file="ConnectorBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The state of one hour of a connector.</summary>
/// <param name="Bucket">The start of the hour (ISO 8601).</param>
/// <param name="Status">The state, or "unknown" without probes.</param>
public sealed record ConnectorBucketDto(string Bucket, string Status);
