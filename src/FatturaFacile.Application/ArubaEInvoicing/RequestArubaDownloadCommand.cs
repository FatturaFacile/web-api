// <copyright file="RequestArubaDownloadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Asks Aruba for an archive with documents of invoices.</summary>
/// <param name="Direction">The direction of the invoices: "in" or "out".</param>
/// <param name="Ids">The invoices, from 1 to 100.</param>
/// <param name="Types">The documents to include.</param>
public sealed record RequestArubaDownloadCommand(string? Direction, IReadOnlyList<Guid?>? Ids, IReadOnlyList<string>? Types)
    : ICommand<ArubaDownloadDto>, ITransactionalRequest;
