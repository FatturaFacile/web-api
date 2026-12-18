// <copyright file="DeleteTimeEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Deletes a draft or rejected entry.</summary>
/// <param name="Id">The entry.</param>
public sealed record DeleteTimeEntryCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
