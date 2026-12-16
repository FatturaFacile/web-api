// <copyright file="PackingCloseResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The closure of a packed order.
/// </summary>
/// <param name="Session">The closed session with its parcels.</param>
/// <param name="DeliveryNote">The delivery note.</param>
/// <param name="PackingList">The packing list.</param>
/// <param name="NextOrder">The next order of the wave waiting to be packed.</param>
public sealed record PackingCloseResultDto(PackingSessionDto Session, PackingDeliveryNoteDto DeliveryNote, PackingSessionListDto PackingList, PackingNextOrderDto? NextOrder);
