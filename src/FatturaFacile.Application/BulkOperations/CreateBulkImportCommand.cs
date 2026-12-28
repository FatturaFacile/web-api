// <copyright file="CreateBulkImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Uploads a file, detects its format and suggests the column mapping.</summary>
/// <param name="Entity">The entity key.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The file.</param>
/// <param name="Delimiter">The delimiter, detected when null.</param>
/// <param name="Encoding">The encoding, detected when null.</param>
public sealed record CreateBulkImportCommand(string? Entity, string? FileName, ReadOnlyMemory<byte>? Content, string? Delimiter, string? Encoding) : IRequest<BulkImportDto>;
