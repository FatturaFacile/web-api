// <copyright file="ProbeConnectorsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Observability;

/// <summary>Which connector to probe.</summary>
/// <param name="Key">The connector, or all.</param>
public sealed record ProbeConnectorsBody(string? Key);
