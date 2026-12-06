// <copyright file="CommissionsLedgerFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Sales.Commissions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host whose chart of accounts and ledger poster are fakes the tests steer: accounts can be declared unknown and the
/// ledger can refuse the accrual or book an entry.
/// </summary>
public sealed class CommissionsLedgerFactory : ApiFactory
{
    public FakeLedger Ledger { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<IChartAccountLookup>(Ledger);
            _ = services.AddSingleton<ICommissionJournalPoster>(Ledger);
        });
    }

    public sealed class FakeLedger : IChartAccountLookup, ICommissionJournalPoster
    {
        public ICollection<Guid> UnknownAccounts { get; } = [];

        public string? Refusal { get; set; }

        public Guid Entry { get; } = Guid.CreateVersion7();

        public CommissionJournalRequest? LastRequest { get; private set; }

        public Task<bool> ExistsAsync(Guid accountId, CancellationToken cancellationToken) =>
            Task.FromResult(!UnknownAccounts.Contains(accountId));

        public Task<CommissionPostingResult> PostAsync(CommissionJournalRequest request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(Refusal is { } reason ? CommissionPostingResult.Refuse(reason) : CommissionPostingResult.Booked(Entry));
        }
    }
}
