// <copyright file="RollbackBulkOperationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Undoes an import or bulk update from its snapshots.</summary>
/// <param name="Id">The operation.</param>
public sealed record RollbackBulkOperationCommand(Guid Id) : IRequest<BulkOperationDto>, ITransactionalRequest;
