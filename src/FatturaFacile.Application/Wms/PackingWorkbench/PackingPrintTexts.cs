// <copyright file="PackingPrintTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The captions of the packing list and of the carrier label, in the language of the request.
/// </summary>
/// <param name="PackingList">The title of the packing list.</param>
/// <param name="Customer">The customer.</param>
/// <param name="DeliveryNote">The delivery note.</param>
/// <param name="TotalWeight">The total weight.</param>
/// <param name="Parcel">The parcel.</param>
/// <param name="Item">The item.</param>
/// <param name="Lot">The lot.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Weight">The weight.</param>
/// <param name="Order">The order.</param>
/// <param name="Wave">The wave.</param>
/// <param name="Tracking">The tracking number.</param>
public sealed record PackingPrintTexts(
    string PackingList,
    string Customer,
    string DeliveryNote,
    string TotalWeight,
    string Parcel,
    string Item,
    string Lot,
    string Quantity,
    string Weight,
    string Order,
    string Wave,
    string Tracking);
