// <copyright file="DeleteEmployeeDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Removes a document; the history of a versioned document stays.</summary>
/// <param name="Id">The document.</param>
public sealed record DeleteEmployeeDocumentCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
