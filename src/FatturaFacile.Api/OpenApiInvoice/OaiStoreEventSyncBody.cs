// <copyright file="OaiStoreEventSyncBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The filters of a store event synchronisation.</summary>
/// <param name="StoreId">The store.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
public sealed record OaiStoreEventSyncBody(string? StoreId, string? FiscalId);
