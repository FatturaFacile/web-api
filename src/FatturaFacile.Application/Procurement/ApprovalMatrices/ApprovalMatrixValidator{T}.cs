// <copyright file="ApprovalMatrixValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// The rules of the creation of an approval matrix (Laravel "StoreProcurementApprovalMatrixRequest" and
/// "StoreInvoiceApprovalMatrixRequest"): a name, at least one tier with a level, an approver and optional thresholds. A
/// procurement matrix also names its target and may give a currency per tier. An approver that is a user has to be a member
/// of the tenant.
/// </summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class ApprovalMatrixValidator<T> : AbstractValidator<T>
{
    private readonly IRepository<TenantMembership> _memberships;
    private readonly ITenantProvider _tenants;
    private readonly bool _procurement;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovalMatrixValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the matrix fields from the request.</param>
    /// <param name="memberships">The memberships of the tenants.</param>
    /// <param name="tenants">The tenant provider.</param>
    /// <param name="procurement">Whether the request is a procurement matrix (target and tier currency) rather than an invoice matrix.</param>
    protected ApprovalMatrixValidator(Func<T, ApprovalMatrixInput> read, IRepository<TenantMembership> memberships, ITenantProvider tenants, bool procurement)
    {
        ArgumentNullException.ThrowIfNull(read);
        _memberships = memberships;
        _tenants = tenants;
        _procurement = procurement;
        if (procurement)
        {
            _ = RuleFor(r => read(r).Target.Value)
                .NotEmpty()
                .WithMessage("The target field is required.")
                .OverridePropertyName("target");
            _ = RuleFor(r => read(r).Target.Value)
                .Must(ApprovalMatrixTargets.IsProcurementTarget)
                .WithMessage("The selected target is invalid.")
                .When(r => !string.IsNullOrWhiteSpace(read(r).Target.Value))
                .OverridePropertyName("target");
        }

        _ = RuleFor(r => read(r).Name.Value)
            .NotEmpty()
            .WithMessage("The name field is required.")
            .OverridePropertyName("name");
        _ = RuleFor(r => read(r).Name.Value)
            .MaximumLength(ApprovalMatrix.TextMaxLength)
            .WithMessage("The name field must not be greater than 255 characters.")
            .OverridePropertyName("name");
        _ = RuleFor(r => read(r).Tiers.Value)
            .NotNull()
            .WithMessage("The tiers field is required.")
            .OverridePropertyName("tiers");
        _ = RuleFor(r => read(r).Tiers.Value)
            .Must(tiers => tiers!.Count > 0)
            .WithMessage("The tiers field must have at least 1 items.")
            .When(r => read(r).Tiers.Value is not null)
            .OverridePropertyName("tiers");
        _ = When(r => read(r).Tiers.Value is { Count: > 0 }, () =>
            RuleFor(r => read(r).Tiers.Value).CustomAsync((tiers, context, cancellationToken) => ValidateTiersAsync(tiers!, context, cancellationToken)));
    }

    private static string Label(string key) => key.Replace('_', ' ');

    private static string Key(int index, string field) => "tiers." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void CheckLevel(ValidationContext<T> context, string key, int? level)
    {
        if (level is not { } value)
        {
            context.AddFailure(key, $"The {Label(key)} field is required.");
        }
        else if (value < ApprovalMatrixTier.MinLevel)
        {
            context.AddFailure(key, $"The {Label(key)} field must be at least {ApprovalMatrixTier.MinLevel.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (value > ApprovalMatrixTier.MaxLevel)
        {
            context.AddFailure(key, $"The {Label(key)} field must not be greater than {ApprovalMatrixTier.MaxLevel.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    private static void Threshold(ValidationContext<T> context, string key, decimal? value)
    {
        if (value is < 0m)
        {
            context.AddFailure(key, $"The {Label(key)} field must be at least 0.");
        }
        else if (value is { } number && !ProcurementInputs.HasAtMostDecimals(number, ApprovalMatrixTier.Scale))
        {
            context.AddFailure(key, $"The {Label(key)} field must have 0-4 decimal places.");
        }
    }

    private static void Currency(ValidationContext<T> context, string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        var trimmed = value.Trim();
        if (trimmed.Length != ApprovalMatrixTier.CurrencyLength)
        {
            context.AddFailure(key, $"The {Label(key)} field must be 3 characters.");
        }
        else if (!trimmed.All(char.IsAsciiLetter))
        {
            context.AddFailure(key, $"The {Label(key)} field must only contain letters.");
        }
    }

    private static void Approver(ValidationContext<T> context, int index, ApprovalMatrixTierInput tier)
    {
        var type = Key(index, "approver_type");
        if (string.IsNullOrWhiteSpace(tier.ApproverType))
        {
            context.AddFailure(type, $"The {Label(type)} field is required.");
        }
        else if (!ApproverTypes.IsValid(tier.ApproverType.Trim()))
        {
            context.AddFailure(type, $"The selected {Label(type)} is invalid.");
        }

        var value = Key(index, "approver_value");
        if (string.IsNullOrWhiteSpace(tier.ApproverValue))
        {
            context.AddFailure(value, $"The {Label(value)} field is required.");
        }
        else if (tier.ApproverValue.Trim().Length > ApprovalMatrixTier.ApproverValueMaxLength)
        {
            context.AddFailure(value, $"The {Label(value)} field must not be greater than 255 characters.");
        }
    }

    private async Task ValidateTiersAsync(IReadOnlyList<ApprovalMatrixTierInput> tiers, ValidationContext<T> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < tiers.Count; index++)
        {
            var tier = tiers[index];
            CheckLevel(context, Key(index, "tier_level"), tier.TierLevel);
            Approver(context, index, tier);
            Threshold(context, Key(index, "threshold_min"), tier.ThresholdMin);
            Threshold(context, Key(index, "threshold_max"), tier.ThresholdMax);
            if (_procurement)
            {
                Currency(context, Key(index, "currency"), tier.Currency);
            }

            if (string.Equals(tier.ApproverType?.Trim(), ApproverTypes.User, StringComparison.Ordinal)
                && !string.IsNullOrWhiteSpace(tier.ApproverValue)
                && !await IsMemberAsync(tier.ApproverValue.Trim(), cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(Key(index, "approver_value"), ProcurementErrors.ApproverNotMemberMessage);
            }
        }
    }

    private async Task<bool> IsMemberAsync(string approver, CancellationToken cancellationToken)
    {
        return Guid.TryParse(approver, out var userId)
            && _tenants.TenantId is { } tenantId
            && await _memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
    }
}
