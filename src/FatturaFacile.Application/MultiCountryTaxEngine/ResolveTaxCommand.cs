// <copyright file="ResolveTaxCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Resolves the tax regime of a supply.</summary>
public sealed record ResolveTaxCommand : TaxSupplyCommand, IRequest<TaxResolutionDto>;
