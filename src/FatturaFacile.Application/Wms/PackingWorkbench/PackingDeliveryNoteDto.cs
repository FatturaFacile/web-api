// <copyright file="PackingDeliveryNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The delivery note issued when an order is closed.
/// </summary>
/// <param name="Id">The delivery note.</param>
/// <param name="Number">The number of the delivery note.</param>
public sealed record PackingDeliveryNoteDto(Guid Id, string? Number);
