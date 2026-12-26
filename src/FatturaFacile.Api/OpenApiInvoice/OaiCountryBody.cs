// <copyright file="OaiCountryBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a synchronisation.</summary>
/// <param name="Country">The country.</param>
public sealed record OaiCountryBody(string? Country);
