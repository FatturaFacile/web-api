// <copyright file="SyncItalianVatF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Aligns the F24 due of a year with the withholding settlements of the ledger.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record SyncItalianVatF24Command(int Year) : ICommand<IReadOnlyList<ItalianVatF24Dto>>, ITransactionalRequest;
