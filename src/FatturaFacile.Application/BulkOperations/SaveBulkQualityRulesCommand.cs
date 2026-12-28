// <copyright file="SaveBulkQualityRulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Saves the quality rules of an entity.</summary>
/// <param name="Input">The request.</param>
public sealed record SaveBulkQualityRulesCommand(SaveBulkQualityRulesInput Input) : IRequest<BulkQualityRulesDto>, ITransactionalRequest;
