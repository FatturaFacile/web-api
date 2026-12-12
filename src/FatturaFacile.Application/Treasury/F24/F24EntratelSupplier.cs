// <copyright file="F24EntratelSupplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The supplier header of an Entratel flow.</summary>
/// <param name="FiscalCode">The fiscal code of the company that sends it.</param>
/// <param name="CreatedAt">When the flow is built (UTC).</param>
public sealed record F24EntratelSupplier(string? FiscalCode, DateTime CreatedAt);
