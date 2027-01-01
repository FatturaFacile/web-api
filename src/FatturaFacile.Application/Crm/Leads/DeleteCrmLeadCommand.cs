// <copyright file="DeleteCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Deletes a lead.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCrmLeadCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
