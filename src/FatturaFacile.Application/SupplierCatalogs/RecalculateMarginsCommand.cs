// <copyright file="RecalculateMarginsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Moves the cost of promoted products to the new net price and adjusts their sale price.</summary>
/// <param name="ReportId">The report id.</param>
/// <param name="Input">The input.</param>
public sealed record RecalculateMarginsCommand(Guid ReportId, RecalculateMarginsInput Input) : IRequest<MarginSummaryDto>, ITransactionalRequest;
