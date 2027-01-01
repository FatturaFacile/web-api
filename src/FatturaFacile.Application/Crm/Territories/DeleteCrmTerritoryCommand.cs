// <copyright file="DeleteCrmTerritoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Deletes a territory and frees its accounts.</summary>
/// <param name="Id">The territory.</param>
public sealed record DeleteCrmTerritoryCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
