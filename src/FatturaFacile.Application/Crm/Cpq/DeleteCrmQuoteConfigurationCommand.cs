// <copyright file="DeleteCrmQuoteConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Deletes a draft or rejected quote.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmQuoteConfigurationCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
