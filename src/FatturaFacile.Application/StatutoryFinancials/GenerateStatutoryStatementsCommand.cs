// <copyright file="GenerateStatutoryStatementsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Generates the statements of a dossier from the ledger.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GenerateStatutoryStatementsCommand(Guid Id) : ICommand<DossierDetailDto>, ITransactionalRequest;
