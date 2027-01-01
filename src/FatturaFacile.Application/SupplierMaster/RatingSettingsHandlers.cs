// <copyright file="RatingSettingsHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads and saves the rating and block policy.</summary>
/// <param name="policy">The policy reader.</param>
/// <param name="settings">The settings.</param>
/// <param name="access">The role gate.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RatingSettingsHandlers(
    SupplierRatingPolicy policy,
    IRepository<SupplierRatingSettings> settings,
    SupplierMasterAccess access,
    SupplierComplianceAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetRatingSettingsQuery, RatingSettingsDto>,
      IRequestHandler<UpdateRatingSettingsCommand, RatingSettingsDto>
{
    /// <inheritdoc/>
    public async Task<RatingSettingsDto> Handle(GetRatingSettingsQuery request, CancellationToken cancellationToken) =>
        RatingSettingsDto.From(await policy.CurrentAsync(cancellationToken).ConfigureAwait(false));

    /// <inheritdoc/>
    public Task<RatingSettingsDto> Handle(UpdateRatingSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return UpdateRatingSettingsCoreAsync(request, cancellationToken);
    }

    private static void Apply(SupplierRatingSettings s, RatingSettingsInput i)
    {
        s.WeightOtif = i.WeightOtif!.Value;
        s.WeightQuality = i.WeightQuality!.Value;
        s.WeightPrice = i.WeightPrice!.Value;
        s.WeightCompliance = i.WeightCompliance!.Value;
        s.MinimumScore = i.MinimumScore!.Value;
        s.TierAThreshold = i.TierAThreshold!.Value;
        s.TierBThreshold = i.TierBThreshold!.Value;
        s.TierCThreshold = i.TierCThreshold!.Value;
        s.BlockModeCreate = i.BlockModeCreate!;
        s.BlockModeApprove = i.BlockModeApprove!;
        s.BlockModeIssue = i.BlockModeIssue!;
        s.BlockModePayment = i.BlockModePayment ?? s.BlockModePayment;
        s.BlockOnCertifications = i.BlockOnCertifications!.Value;
        s.BlockOnRating = i.BlockOnRating!.Value;
        s.BlockOnStatus = i.BlockOnStatus!.Value;
        s.AlertDays = string.Join(',', i.AlertDays!.Distinct().OrderDescending().Select(d => d.ToString(CultureInfo.InvariantCulture)));
        s.OtifToleranceDays = i.OtifToleranceDays!.Value;
        s.OtifTolerancePercent = i.OtifTolerancePercent!.Value;
        s.EvaluationMonths = i.EvaluationMonths!.Value;
    }

    private async Task<RatingSettingsDto> UpdateRatingSettingsCoreAsync(UpdateRatingSettingsCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync("configure", cancellationToken).ConfigureAwait(false);
        var existing = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var current = existing is null ? null : await settings.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (current is null)
        {
            current = new SupplierRatingSettings();
            await settings.AddAsync(current, cancellationToken).ConfigureAwait(false);
        }

        Apply(current, request.Input);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["minimum_score"] = current.MinimumScore,
            ["block_mode_create"] = current.BlockModeCreate,
            ["block_mode_approve"] = current.BlockModeApprove,
            ["block_mode_issue"] = current.BlockModeIssue,
            ["block_mode_payment"] = current.BlockModePayment,
        };
        await audit.RecordAsync("SUPPLIER_RATING_SETTINGS_UPDATED", nameof(SupplierRatingSettings), current.Id, values, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RatingSettingsDto.From(current);
    }
}
