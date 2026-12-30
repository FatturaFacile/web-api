// <copyright file="PreviewBulkImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Checks the first rows, or the whole file, without writing records.</summary>
/// <param name="Id">The operation.</param>
/// <param name="Input">The options.</param>
public sealed record PreviewBulkImportCommand(Guid Id, BulkImportInput Input) : IRequest<BulkPreviewDto>, ITransactionalRequest;
