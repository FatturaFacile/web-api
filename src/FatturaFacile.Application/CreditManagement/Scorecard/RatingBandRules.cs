// <copyright file="RatingBandRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The rules of a rating band (Laravel "RatingBandRequest").</summary>
public static class RatingBandRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">The presence of the mandatory fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IRatingBandBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, presence, 10);
        ContractRules.Text(failures, "name", body.Name, presence, 120);
        ContractRules.Amount(failures, "min_score", body.MinScore, presence, 0m, 100m);
        ContractRules.Amount(failures, "max_score", body.MaxScore, presence, 0m, 100m);
        ContractRules.OneOf(failures, "risk_level", body.RiskLevel, presence, CreditRiskLevels.All);
        ContractRules.Amount(failures, "limit_multiplier", body.LimitMultiplier, presence, 0m, 100m);
        ContractRules.Amount(failures, "limit_ceiling", body.LimitCeiling, presence, 0m, 999_999_999_999m);
        if (body.MinScore.Value is { } min && body.MaxScore.Value is { } max && max < min)
        {
            ContractRules.Add(failures, "max_score", "The max score field must be greater than or equal to " + min.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".");
        }
    }

    /// <summary>Copies the sent fields to a band.</summary>
    /// <param name="band">The band.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(CreditRatingBand band, IRatingBandBody body)
    {
        ArgumentNullException.ThrowIfNull(band);
        ArgumentNullException.ThrowIfNull(body);
        band.Code = body.Code.Value ?? band.Code;
        band.Name = body.Name.Value ?? band.Name;
        band.MinScore = body.MinScore.Value ?? band.MinScore;
        band.MaxScore = body.MaxScore.Value ?? band.MaxScore;
        band.RiskLevel = body.RiskLevel.Value ?? band.RiskLevel;
        band.LimitMultiplier = body.LimitMultiplier.Value ?? band.LimitMultiplier;
        band.LimitCeiling = body.LimitCeiling.Value ?? band.LimitCeiling;
    }
}
