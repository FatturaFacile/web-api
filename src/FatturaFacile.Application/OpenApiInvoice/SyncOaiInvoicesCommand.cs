// <copyright file="SyncOaiInvoicesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Mirrors the remote invoices of a country.</summary>
/// <param name="Country">The country; Italy when empty.</param>
/// <param name="FiscalId">The company.</param>
/// <param name="State">The states.</param>
/// <param name="Direction">The directions.</param>
public sealed record SyncOaiInvoicesCommand(string? Country, string? FiscalId, IReadOnlyList<string>? State, IReadOnlyList<string>? Direction)
    : IRequest<OaiMirrorResultDto>;
