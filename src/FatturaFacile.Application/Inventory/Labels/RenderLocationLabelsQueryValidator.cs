// <copyright file="RenderLocationLabelsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Validates <see cref="RenderLocationLabelsQuery"/> (the legacy "LocationLabelsRequest").
/// </summary>
public sealed class RenderLocationLabelsQueryValidator : AbstractValidator<RenderLocationLabelsQuery>
{
    /// <summary>
    /// The most bins a sheet can print.
    /// </summary>
    public const int MaxBins = 500;

    /// <summary>
    /// The formats a sheet can be printed in.
    /// </summary>
    public static readonly IReadOnlyList<string> Formats = ["pdf", "zpl"];

    /// <summary>
    /// The label sizes in millimetres.
    /// </summary>
    public static readonly IReadOnlyList<string> Sizes = ["100x50", "50x25"];

    private readonly IRepository<WarehouseBin> _bins;

    /// <summary>
    /// Initializes a new instance of the <see cref="RenderLocationLabelsQueryValidator"/> class.
    /// </summary>
    /// <param name="bins">The bins.</param>
    public RenderLocationLabelsQueryValidator(IRepository<WarehouseBin> bins)
    {
        _bins = bins;
        _ = RuleFor(q => q.BinIds.Value)
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("The bin ids field is required.")
            .OverridePropertyName("bin_ids");
        _ = RuleFor(q => q.BinIds.Value)
            .Must(ids => ids is null || ids.Count <= MaxBins)
            .WithMessage($"The bin ids field must not have more than {MaxBins.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("bin_ids");
        this.Required(q => q.Format.Value, "format");
        this.OneOf(q => q.Format.Value, "format", Formats);
        this.OneOf(q => q.Size.Value, "size", Sizes);
        _ = RuleFor(q => q).CustomAsync(ValidateBinsAsync);
    }

    private async Task ValidateBinsAsync(RenderLocationLabelsQuery query, ValidationContext<RenderLocationLabelsQuery> context, CancellationToken cancellationToken)
    {
        if (query.BinIds.Value is not { Count: > 0 } ids)
        {
            return;
        }

        var parsed = new Guid?[ids.Count];
        for (var index = 0; index < ids.Count; index++)
        {
            if (Guid.TryParse(ids[index], out var id))
            {
                parsed[index] = id;
            }
            else
            {
                context.AddFailure("bin_ids." + index.ToString(CultureInfo.InvariantCulture), $"The {InventoryRules.Label("bin_ids.*")} field must be a valid UUID.");
            }
        }

        var wanted = parsed.OfType<Guid>().Distinct().ToArray();
        var known = (await _bins.ListAsync(b => wanted.Contains(b.Id), cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        for (var index = 0; index < parsed.Length; index++)
        {
            if (parsed[index] is { } id && !known.Contains(id))
            {
                context.AddFailure("bin_ids." + index.ToString(CultureInfo.InvariantCulture), $"The selected {InventoryRules.Label("bin_ids.*")} is invalid.");
            }
        }
    }
}
