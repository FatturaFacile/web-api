// <copyright file="DeleteSavedQueryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a saved query with its shares.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteSavedQueryCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
