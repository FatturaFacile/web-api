// <copyright file="DeleteEmailBlacklistEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Removes an address of the active company from the suppression list; global entries cannot be removed.
/// </summary>
/// <param name="Id">The entry.</param>
public sealed record DeleteEmailBlacklistEntryCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
