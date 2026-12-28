// <copyright file="DeleteTaxCreditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Deletes a credit that no F24 uses.</summary>
/// <param name="Id">The credit.</param>
public sealed record DeleteTaxCreditCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
