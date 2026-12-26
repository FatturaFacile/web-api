// <copyright file="OaiActivateStoreBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a store activation.</summary>
/// <param name="Years">The years of activation.</param>
public sealed record OaiActivateStoreBody(int? Years);
