// <copyright file="FinalizeItalianVatAnnualCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Recalculates and closes a reconciled year. Not transactional: the recalculation is kept when the year does not
/// reconcile.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record FinalizeItalianVatAnnualCommand(int Year) : ICommand<ItalianVatAnnualDto>;
