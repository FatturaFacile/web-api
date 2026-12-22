// <copyright file="DeleteSelfInvoiceRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Deletes a classification rule of the company.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteSelfInvoiceRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
