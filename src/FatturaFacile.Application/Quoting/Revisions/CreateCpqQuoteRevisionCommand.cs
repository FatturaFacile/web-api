// <copyright file="CreateCpqQuoteRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quoting.Quotes;

namespace FatturaFacile.Application.Quoting.Revisions;

/// <summary>
/// Clones the latest revision of a quote into a new draft with the next revision number (Laravel "CreateNewQuoteRevisionCommand").
/// </summary>
/// <param name="Id">The revision to start from.</param>
public sealed record CreateCpqQuoteRevisionCommand(Guid Id) : ICommand<CpqQuoteDto>, ITransactionalRequest;
