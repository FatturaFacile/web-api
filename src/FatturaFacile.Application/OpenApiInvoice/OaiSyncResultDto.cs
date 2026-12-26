// <copyright file="OaiSyncResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The outcome of a synchronisation.</summary>
/// <param name="Synced">The rows created or updated.</param>
/// <param name="Removed">The rows that no longer exist remotely.</param>
public sealed record OaiSyncResultDto(int Synced, int Removed);
