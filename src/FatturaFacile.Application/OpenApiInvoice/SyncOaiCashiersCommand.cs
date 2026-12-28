// <copyright file="SyncOaiCashiersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Mirrors the remote cashiers.</summary>
public sealed record SyncOaiCashiersCommand : IRequest<OaiSyncResultDto>;
