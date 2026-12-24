// <copyright file="GetTaxEngineDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Gets every text and catalogue of the module in the language of the request.</summary>
public sealed record GetTaxEngineDictionaryQuery : IRequest<TaxEngineDictionaryDto>;
