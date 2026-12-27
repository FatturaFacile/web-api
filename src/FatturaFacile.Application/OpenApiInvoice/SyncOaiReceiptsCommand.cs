// <copyright file="SyncOaiReceiptsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Mirrors the remote receipts or e-receipts.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
public sealed record SyncOaiReceiptsCommand(string Segment) : IRequest<OaiMirrorResultDto>;
