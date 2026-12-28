// <copyright file="SyncOaiConfigurationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Mirrors the remote configurations of one country, or of every enabled one.</summary>
/// <param name="Country">The country.</param>
public sealed record SyncOaiConfigurationsCommand(string? Country) : IRequest<OaiSyncResultDto>;
