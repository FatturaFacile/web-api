// <copyright file="SyncOaiEreportsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Mirrors the remote French reports.</summary>
/// <param name="FiscalId">The company to read, or all.</param>
/// <param name="State">The state to read, or all.</param>
/// <param name="Type">The type to read, or all.</param>
/// <param name="Kind">The kind to read, or all.</param>
public sealed record SyncOaiEreportsCommand(string? FiscalId, string? State, string? Type, string? Kind) : IRequest<OaiSyncResultDto>;
