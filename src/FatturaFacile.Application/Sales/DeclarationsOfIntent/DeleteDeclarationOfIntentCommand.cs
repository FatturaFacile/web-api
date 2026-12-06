// <copyright file="DeleteDeclarationOfIntentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Deletes a declaration of intent that was never consumed ("DELETE /api/v1/invoicing/declarations-of-intent/{id}").
/// </summary>
/// <param name="Id">The declaration identifier.</param>
public sealed record DeleteDeclarationOfIntentCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
