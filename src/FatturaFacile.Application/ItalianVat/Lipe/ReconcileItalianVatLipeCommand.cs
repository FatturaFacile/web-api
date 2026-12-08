// <copyright file="ReconcileItalianVatLipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Re-runs the reconciliation of a communication against the current ledger.
/// </summary>
/// <param name="Id">The identifier.</param>
public sealed record ReconcileItalianVatLipeCommand(Guid Id) : ICommand<ItalianVatLipeDto>, ITransactionalRequest;
