// <copyright file="CloseCorrispettiviDayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Freezes the totals of a day, once, and hands them to the channel.</summary>
/// <param name="Date">The day, as yyyy-MM-dd.</param>
public sealed record CloseCorrispettiviDayCommand(string Date) : IRequest<IReadOnlyList<CorrispettiviRowDto>>;
