// <copyright file="OaiDiscardStoreBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a store discard.</summary>
/// <param name="Reason">Why the store is decommissioned.</param>
public sealed record OaiDiscardStoreBody(string? Reason);
