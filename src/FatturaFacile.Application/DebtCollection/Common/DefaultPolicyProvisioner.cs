// <copyright file="DefaultPolicyProvisioner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// Gives a company that has no dunning policy yet the two standard ones, so the proposal works from the first day: Swiss (Art. 104 CO)
/// and Italian (D.Lgs. 231/2002), valid for any currency. The figures are a starting point the company edits (Laravel
/// "DefaultPolicyProvisioner").
/// </summary>
/// <param name="policies">The policies.</param>
/// <param name="levels">The levels.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DefaultPolicyProvisioner(IRepository<DunningPolicy> policies, IRepository<DunningPolicyLevel> levels, IUnitOfWork unitOfWork)
{
    private static readonly LevelSeed[] Swiss =
    [
        Row(level: 0, minDays: 1, fee: 0m, interest: false, legal: false, [DunningChannels.Email, DunningChannels.Sms, DunningChannels.WhatsApp]),
        Row(level: 1, minDays: 10, fee: 0m, interest: false, legal: false, [DunningChannels.Email, DunningChannels.RegisteredMail]),
        Row(level: 2, minDays: 30, fee: 20m, interest: true, legal: false, [DunningChannels.Email, DunningChannels.RegisteredMail]),
        Row(level: 3, minDays: 45, fee: 30m, interest: true, legal: true, [DunningChannels.RegisteredMail]),
    ];

    private static readonly LevelSeed[] Italian =
    [
        Row(level: 0, minDays: 1, fee: 0m, interest: false, legal: false, [DunningChannels.Email, DunningChannels.Sms, DunningChannels.WhatsApp]),
        Row(level: 1, minDays: 10, fee: 0m, interest: false, legal: false, [DunningChannels.Email, DunningChannels.Pec]),
        Row(level: 2, minDays: 30, fee: 20m, interest: true, legal: false, [DunningChannels.Email, DunningChannels.Pec]),
        Row(level: 3, minDays: 45, fee: 40m, interest: true, legal: true, [DunningChannels.Pec, DunningChannels.RegisteredMail]),
    ];

    /// <summary>Creates the standard policies when the company has none.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the policies are saved.</returns>
    public async Task EnsureAsync(CancellationToken cancellationToken)
    {
        if (await policies.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        await AddAsync(DebtJurisdictions.Switzerland, Swiss, cancellationToken).ConfigureAwait(false);
        await AddAsync(DebtJurisdictions.Italy, Italian, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static LevelSeed Row(int level, int minDays, decimal fee, bool interest, bool legal, string[] channels) =>
        new(level, minDays, level == 0 ? 0 : 10, level == 0 ? 7 : 10, fee, interest, legal, channels);

    private async Task AddAsync(string jurisdiction, LevelSeed[] seeds, CancellationToken cancellationToken)
    {
        var policy = new DunningPolicy { Name = jurisdiction, Jurisdiction = jurisdiction, IsDefault = true, IsActive = true };
        await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        foreach (var seed in seeds)
        {
            await levels.AddAsync(
                new DunningPolicyLevel
                {
                    PolicyId = policy.Id,
                    Level = seed.Level,
                    MinDaysOverdue = seed.MinDays,
                    WaitDays = seed.Wait,
                    DeadlineDays = seed.Deadline,
                    FeeAmount = seed.Fee,
                    ChargeInterest = seed.Interest,
                    LegalWarning = seed.Legal,
                    Channels = DunningChannels.Join(seed.Channels),
                    IsActive = true,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private sealed record LevelSeed(int Level, int MinDays, int Wait, int Deadline, decimal Fee, bool Interest, bool Legal, string[] Channels);
}
