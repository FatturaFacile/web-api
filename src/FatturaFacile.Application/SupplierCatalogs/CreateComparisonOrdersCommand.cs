// <copyright file="CreateComparisonOrdersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Creates one draft purchase order per supplier and currency.</summary>
/// <param name="Input">The input.</param>
public sealed record CreateComparisonOrdersCommand(CreateComparisonOrdersInput Input) : IRequest<ComparisonOrdersDto>, ITransactionalRequest;
