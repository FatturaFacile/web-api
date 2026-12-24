// <copyright file="DeleteTaxF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Deletes an editable delegation and releases its credits.</summary>
/// <param name="Id">The delegation.</param>
public sealed record DeleteTaxF24Command(Guid Id) : ICommand<Unit>, ITransactionalRequest;
