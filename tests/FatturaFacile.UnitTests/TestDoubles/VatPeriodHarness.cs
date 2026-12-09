// <copyright file="VatPeriodHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real service of the VAT period settlements: the VAT settlement harness, a repository of locked periods and
/// the <see cref="VatPeriodSettlementService"/> on top of them.
/// </summary>
public sealed class VatPeriodHarness
{
    /// <summary>
    /// The snapshot of a calculation that the periods of the harness carry.
    /// </summary>
    public const string Calculation = /*lang=json,strict*/ """{"status":"calculated","payable_amount":"110.00","flag":true,"details":null,"rate_breakdown":[{"rate":"22.00"}],"nested":{"first_value":1}}""";

    /// <summary>
    /// Initializes a new instance of the <see cref="VatPeriodHarness"/> class.
    /// </summary>
    public VatPeriodHarness()
    {
        Service = new VatPeriodSettlementService(Vat.Calculation, Periods, Vat.Settlements, Vat.Ledger.ActorService);
    }

    /// <summary>
    /// Gets the VAT settlement harness.
    /// </summary>
    public VatSettlementHarness Vat { get; } = new();

    /// <summary>
    /// Gets the locked periods.
    /// </summary>
    public InMemoryRepository<VatSettlementPeriod> Periods { get; } = new();

    /// <summary>
    /// Gets the period settlement service.
    /// </summary>
    public VatPeriodSettlementService Service { get; }

    /// <summary>
    /// Adds a locked monthly period of 2026 to the repository.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <param name="calculationJson">The snapshot of the calculation.</param>
    /// <returns>The period.</returns>
    public VatSettlementPeriod AddPeriod(int month = 3, string calculationJson = Calculation)
    {
        var first = new DateOnly(2026, month, 1);
        var period = new VatSettlementPeriod("IT", VatPeriodicities.Monthly, first, first.AddMonths(1).AddDays(-1), VatPeriodicities.RegimeEffective, null, calculationJson, 110m, null);
        period.Lock(Vat.Ledger.Now, Vat.Ledger.UserId);
        Periods.Items.Add(period);
        return period;
    }
}
