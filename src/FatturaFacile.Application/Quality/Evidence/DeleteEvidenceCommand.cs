// <copyright file="DeleteEvidenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Removes an evidence from its record; the file is kept for the audit trail.</summary>
/// <param name="Id">The evidence.</param>
public sealed record DeleteEvidenceCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
