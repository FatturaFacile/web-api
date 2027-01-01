// <copyright file="DeleteCrmPartnerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Deletes a partner.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmPartnerCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
