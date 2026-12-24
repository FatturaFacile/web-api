// <copyright file="GetTaxSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Gets the cross-border settings of the company.</summary>
public sealed record GetTaxSettingsQuery : IRequest<TaxSettingsDto>;
