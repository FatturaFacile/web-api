// <copyright file="GeneratePeppolXmlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Builds the UBL 2.1 document of a supply.</summary>
public sealed record GeneratePeppolXmlCommand : TaxSupplyCommand, IRequest<PeppolXmlDto>;
