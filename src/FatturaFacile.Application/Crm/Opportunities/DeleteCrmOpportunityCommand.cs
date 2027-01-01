// <copyright file="DeleteCrmOpportunityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Deletes a deal.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCrmOpportunityCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
