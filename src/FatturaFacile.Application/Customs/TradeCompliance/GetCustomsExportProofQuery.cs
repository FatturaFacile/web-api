// <copyright file="GetCustomsExportProofQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Gets the proof of export of a declaration.</summary>
/// <param name="Id">The declaration.</param>
public sealed record GetCustomsExportProofQuery(Guid Id) : IRequest<CustomsExportProofDto>;
