// <copyright file="StampDutyF24Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The F24 data of the stamp duty of a quarter.
/// </summary>
/// <param name="Tributo">The codice tributo.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Deferrable">Whether the payment may be deferred.</param>
public sealed record StampDutyF24Dto(string Tributo, DateOnly DueDate, bool Deferrable);
