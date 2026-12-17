// <copyright file="DeleteRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Deletes a draft revision.</summary>
/// <param name="Id">The revision.</param>
public sealed record DeleteRevisionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
