// <copyright file="CalculateItalianVatAnnualCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Calculates, or recalculates, a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record CalculateItalianVatAnnualCommand(int Year) : ICommand<ItalianVatAnnualDto>, ITransactionalRequest;
