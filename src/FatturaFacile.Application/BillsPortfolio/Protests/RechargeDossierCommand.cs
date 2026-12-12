// <copyright file="RechargeDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Charges the costs of a case back to the customer with a draft debit note.</summary>
/// <param name="Id">The case.</param>
public sealed record RechargeDossierCommand(Guid Id) : ICommand<DossierDto>, ITransactionalRequest;
