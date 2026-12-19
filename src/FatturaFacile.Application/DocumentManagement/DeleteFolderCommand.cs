// <copyright file="DeleteFolderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Deletes an empty folder (owners and administrators).</summary>
/// <param name="Id">The folder.</param>
public sealed record DeleteFolderCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
