// <copyright file="RefreshCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Re-reads what is still owed on the invoices of a case; a case with nothing outstanding is resolved.</summary>
/// <param name="Id">The case.</param>
public sealed record RefreshCaseCommand(Guid Id) : ICommand<CollectionCaseDto>, ITransactionalRequest;
