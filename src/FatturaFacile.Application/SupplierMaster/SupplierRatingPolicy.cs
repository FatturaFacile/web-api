// <copyright file="SupplierRatingPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the rating and block policy of the company; the defaults apply until it is saved.</summary>
/// <param name="settings">The settings.</param>
public sealed class SupplierRatingPolicy(IRepository<SupplierRatingSettings> settings)
{
    /// <summary>Gets the policy.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved policy, or the defaults.</returns>
    public async Task<SupplierRatingSettings> CurrentAsync(CancellationToken cancellationToken) =>
        (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new SupplierRatingSettings();

    /// <summary>Gets the block mode of a stage.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="stage">The stage.</param>
    /// <returns>off, warn or block.</returns>
    public static string ModeFor(SupplierRatingSettings policy, string stage)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return stage switch
        {
            SupplierMasterRules.CreateStage => policy.BlockModeCreate,
            SupplierMasterRules.ApproveStage => policy.BlockModeApprove,
            SupplierMasterRules.PaymentStage => policy.BlockModePayment,
            _ => policy.BlockModeIssue,
        };
    }
}
