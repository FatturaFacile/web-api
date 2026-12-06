// <copyright file="DeliveryNoteContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// The customer summary shown on a delivery note.
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The company name, else the full name of the person.</param>
public sealed record DeliveryNoteContactDto(Guid Id, string Name);
