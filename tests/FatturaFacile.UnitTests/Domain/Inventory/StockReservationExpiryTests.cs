// <copyright file="StockReservationExpiryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockReservationExpiryTests
{
    [Fact]
    public void NewReservation_IsActive_AndHasNoExpiry()
    {
        var reservation = new StockReservation(Guid.CreateVersion7(), Guid.CreateVersion7(), 5m);

        Assert.True(reservation.IsActive);
        Assert.Null(reservation.ExpiresAt);
    }

    [Fact]
    public void ExpireAt_StoresTheMoment_AndNullClearsIt()
    {
        var reservation = new StockReservation(Guid.CreateVersion7(), Guid.CreateVersion7(), 5m);
        var moment = new DateTime(2027, 1, 5, 9, 30, 0, DateTimeKind.Utc);

        reservation.ExpireAt(moment);
        var set = reservation.ExpiresAt;
        reservation.ExpireAt(null);

        Assert.Equal(moment, set);
        Assert.Null(reservation.ExpiresAt);
    }

    [Fact]
    public void Release_MakesTheReservationInactive()
    {
        var reservation = new StockReservation(Guid.CreateVersion7(), Guid.CreateVersion7(), 5m);

        reservation.Release();

        Assert.False(reservation.IsActive);
        Assert.Equal(StockReservation.Released, reservation.Status);
    }
}
