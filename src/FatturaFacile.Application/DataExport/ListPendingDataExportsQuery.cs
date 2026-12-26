// <copyright file="ListPendingDataExportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Lists the due schedules and the queued exports of the current tenant.</summary>
public sealed record ListPendingDataExportsQuery : IRequest<PendingDataExportsDto>;
