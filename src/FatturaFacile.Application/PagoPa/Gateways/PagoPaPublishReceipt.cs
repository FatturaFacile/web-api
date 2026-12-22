// <copyright file="PagoPaPublishReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>What GPD answered when a debt position was published.</summary>
/// <param name="ExternalId">The identifier GPD acknowledged the position with.</param>
/// <param name="PublishedAt">When it was published.</param>
public sealed record PagoPaPublishReceipt(string ExternalId, DateTime PublishedAt);
