// <copyright file="PreviewBulkUpdateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Shows what a bulk update would do, without writing.</summary>
/// <param name="Input">The request.</param>
public sealed record PreviewBulkUpdateQuery(BulkUpdateInput Input) : IRequest<BulkUpdatePreviewDto>;
