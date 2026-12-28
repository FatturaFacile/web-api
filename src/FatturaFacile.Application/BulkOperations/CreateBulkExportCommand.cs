// <copyright file="CreateBulkExportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Writes the file of an export.</summary>
/// <param name="Input">The request.</param>
public sealed record CreateBulkExportCommand(BulkExportInput Input) : IRequest<BulkOperationDto>;
