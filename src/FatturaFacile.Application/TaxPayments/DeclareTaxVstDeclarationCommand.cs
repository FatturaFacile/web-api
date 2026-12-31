// <copyright file="DeclareTaxVstDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Marks a declaration as filed with the ESTV.</summary>
/// <param name="Id">The declaration.</param>
public sealed record DeclareTaxVstDeclarationCommand(Guid Id) : ICommand<TaxVstDeclarationDto>, ITransactionalRequest;
