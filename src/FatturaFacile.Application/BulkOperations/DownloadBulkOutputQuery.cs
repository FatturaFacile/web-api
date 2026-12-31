// <copyright file="DownloadBulkOutputQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Reads the file an export produced.</summary>
/// <param name="Id">The operation.</param>
public sealed record DownloadBulkOutputQuery(Guid Id) : IRequest<BulkFile>;
