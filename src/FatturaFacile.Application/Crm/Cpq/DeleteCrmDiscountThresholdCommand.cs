// <copyright file="DeleteCrmDiscountThresholdCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Deletes a threshold.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmDiscountThresholdCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
