// <copyright file="QueueOcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the text of the current version of a document.</summary>
/// <param name="Id">The document.</param>
public sealed record QueueOcrCommand(Guid Id) : ICommand<DmsOcrJobDto>, ITransactionalRequest;
