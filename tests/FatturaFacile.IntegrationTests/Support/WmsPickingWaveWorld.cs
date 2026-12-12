// <copyright file="WmsPickingWaveWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The records of a company prepared to simulate picking waves.
/// </summary>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Customer">The customer of the first three orders.</param>
/// <param name="OtherCustomer">The customer of the fourth order.</param>
/// <param name="Express">The express order (one line, 4 units, 10 kg), due in a day, to Italy.</param>
/// <param name="Standard">The order of two lines (8 and 2 units, 25 kg) shipped by the carrier, due in two days, to Switzerland.</param>
/// <param name="Economy">The economy order (5 units of the second item, 12.5 kg), due in three days.</param>
/// <param name="Late">The order of the other customer (1 unit, 2.5 kg), due in four days.</param>
/// <param name="Covered">The order a pick list already covers.</param>
/// <param name="Carrier">The shipping carrier (code "DHL").</param>
/// <param name="CategoryOfSecondItem">The category of the second stock item.</param>
/// <param name="Cart">A picking cart of six compartments.</param>
public sealed record WmsPickingWaveWorld(
    Guid Warehouse,
    Guid Customer,
    Guid OtherCustomer,
    Guid Express,
    Guid Standard,
    Guid Economy,
    Guid Late,
    Guid Covered,
    Guid Carrier,
    Guid CategoryOfSecondItem,
    Guid Cart);
