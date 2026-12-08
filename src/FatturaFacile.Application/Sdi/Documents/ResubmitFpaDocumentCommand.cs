// <copyright file="ResubmitFpaDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Creates the linked draft revision of a rejected envelope.
/// </summary>
/// <param name="Id">The rejected envelope.</param>
public sealed record ResubmitFpaDocumentCommand(Guid Id) : ICommand<FpaDocumentDto>, ITransactionalRequest;
