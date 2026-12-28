// <copyright file="GetCorrispettiviRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The register of a month.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
public sealed record GetCorrispettiviRegisterQuery(int? Year, int? Month) : IRequest<CorrispettiviRegisterDto>;
