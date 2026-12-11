// <copyright file="StockReservationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockReservationTests
{
    [Fact]
    public void NewReservation_IsActive_AndRemembersWhatItIsHeldFor()
    {
        var item = Guid.CreateVersion7();
        var warehouse = Guid.CreateVersion7();
        var lot = Guid.CreateVersion7();
        var document = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        var reservation = new StockReservation(item, warehouse, 4m);

        reservation.HeldFor(lot, "portal_movement_requests", document, user);
        reservation.AssignCompany(company);
        reservation.AssignTenant(Guid.Empty);

        Assert.Equal((item, warehouse, 4m, StockReservation.Active), (reservation.StockItemId, reservation.WarehouseId, reservation.Quantity, reservation.Status));
        Assert.Equal((lot, "portal_movement_requests", document, user, company), (reservation.LotId, reservation.ReservedForType, reservation.ReservedForId, reservation.ReservedByUserId, reservation.CompanyId));
    }

    [Fact]
    public void Release_MarksTheReservationReleased()
    {
        var reservation = new StockReservation(Guid.CreateVersion7(), Guid.CreateVersion7(), 4m);

        reservation.Release();

        Assert.Equal(StockReservation.Released, reservation.Status);
    }

    [Fact]
    public void Line_KeepsTheShareOfAStockRecord()
    {
        var reservation = Guid.CreateVersion7();
        var quant = Guid.CreateVersion7();
        var line = new StockReservationLine(reservation, quant, 2.5m);

        line.AssignTenant(Guid.Empty);

        Assert.Equal((reservation, quant, 2.5m, Guid.Empty), (line.StockReservationId, line.StockQuantId, line.Quantity, line.TenantId));
    }
}
