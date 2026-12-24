// <copyright file="GetTaxVstDeclarationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Shows a declaration.</summary>
/// <param name="Id">The declaration.</param>
public sealed record GetTaxVstDeclarationQuery(Guid Id) : IQuery<TaxVstDeclarationDto>;
