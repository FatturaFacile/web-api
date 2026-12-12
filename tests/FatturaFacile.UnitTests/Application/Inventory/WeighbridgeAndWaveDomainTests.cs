// <copyright file="WeighbridgeAndWaveDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class WeighbridgeAndWaveDomainTests
{
    private static readonly DateTime Now = new(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Ticket_TakesTheHeavierWeightAsGross()
    {
        var loaded = new WeighbridgeTicket("T-1", Guid.NewGuid(), WeighbridgeTicket.Outbound, 20000m, Now);
        var empty = new WeighbridgeTicket("T-2", Guid.NewGuid(), WeighbridgeTicket.Inbound, 12000m, Now);

        loaded.CloseWith(12000m, Now.AddMinutes(5), usedStoredTare: true);
        empty.CloseWith(20000m, Now.AddMinutes(5), usedStoredTare: false);

        Assert.Equal((20000m, 12000m, 8000m), (loaded.GrossKg!.Value, loaded.TareKg!.Value, loaded.NetKg!.Value));
        Assert.Equal((20000m, 12000m, 8000m), (empty.GrossKg!.Value, empty.TareKg!.Value, empty.NetKg!.Value));
        Assert.True(loaded.UsedStoredTare);
        Assert.Equal(WeighbridgeTicket.Closed, loaded.Status);
    }

    [Fact]
    public void Ticket_IsDescribedAndBilled()
    {
        var ticket = new WeighbridgeTicket("T-3", Guid.NewGuid(), WeighbridgeTicket.Inbound, 1m, Now);
        var contact = Guid.NewGuid();
        var item = Guid.NewGuid();
        var line = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        ticket.AssignTenant(tenant);
        ticket.Describe(contact, item);
        ticket.BillOn(line, "m3", 1500m, 5m);

        Assert.Equal((tenant, contact, item, line), (ticket.TenantId!.Value, ticket.ContactId!.Value, ticket.StockItemId!.Value, ticket.DeliveryNoteItemId!.Value));
        Assert.Equal((WeighbridgeTicket.Billed, "m3", 1500m, 5m), (ticket.Status, ticket.BillingUom, ticket.DensityKgM3, ticket.BilledQuantity));
    }

    [Fact]
    public void Wave_ReleasesAndCloses()
    {
        var wave = new PickWave(Guid.NewGuid(), "WAVE-1", Guid.NewGuid());
        var picker = Guid.NewGuid();
        var company = Guid.NewGuid();

        wave.AssignTenant(Guid.NewGuid());
        wave.AssignCompany(company);
        wave.Release(picker, "notes", Now);
        wave.SetShortages("[]");
        wave.Close(PickWave.Cancelled, Now.AddHours(1));

        Assert.Equal((PickWave.Cancelled, picker, "notes", "[]", company), (wave.Status, wave.AssignedPickerUserId!.Value, wave.Notes, wave.Shortages, wave.CompanyId!.Value));
        Assert.Equal((Now, Now.AddHours(1)), (wave.ReleasedAt!.Value, wave.CompletedAt!.Value));
    }
}
