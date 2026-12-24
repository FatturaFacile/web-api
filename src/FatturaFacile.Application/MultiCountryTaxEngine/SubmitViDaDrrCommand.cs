// <copyright file="SubmitViDaDrrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Records the ViDA digital reporting record of a supply.</summary>
public sealed record SubmitViDaDrrCommand : TaxSupplyCommand, IRequest<ViDaDrrSubmissionDto>;
