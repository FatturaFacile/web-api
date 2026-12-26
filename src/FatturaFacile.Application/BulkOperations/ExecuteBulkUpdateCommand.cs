// <copyright file="ExecuteBulkUpdateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Changes the selected records and keeps their previous values for the rollback.</summary>
/// <param name="Input">The request.</param>
public sealed record ExecuteBulkUpdateCommand(BulkUpdateInput Input) : IRequest<BulkOperationDto>, ITransactionalRequest;
