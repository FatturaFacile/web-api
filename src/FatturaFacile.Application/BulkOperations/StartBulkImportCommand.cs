// <copyright file="StartBulkImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Imports the whole file.</summary>
/// <param name="Id">The operation.</param>
/// <param name="Input">The options.</param>
public sealed record StartBulkImportCommand(Guid Id, BulkImportInput Input) : IRequest<BulkOperationDto>, ITransactionalRequest;
