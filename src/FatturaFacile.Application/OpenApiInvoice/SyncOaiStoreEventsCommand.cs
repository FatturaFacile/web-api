// <copyright file="SyncOaiStoreEventsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Mirrors the remote store events.</summary>
/// <param name="StoreId">The store to read, or all.</param>
/// <param name="FiscalId">The company to read, or all.</param>
public sealed record SyncOaiStoreEventsCommand(string? StoreId, string? FiscalId) : IRequest<OaiSyncResultDto>;
