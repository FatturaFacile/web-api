// <copyright file="CrmForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>A saved forecast.</summary>
public sealed class CrmForecastDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the period.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>Gets or sets the representative, empty for the team.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the pipeline.</summary>
    public string PipelineAmount { get; set; } = "0.00";

    /// <summary>Gets or sets the best case.</summary>
    public string BestCaseAmount { get; set; } = "0.00";

    /// <summary>Gets or sets the commit.</summary>
    public string CommitAmount { get; set; } = "0.00";

    /// <summary>Gets or sets the won amount.</summary>
    public string ClosedAmount { get; set; } = "0.00";

    /// <summary>Gets or sets the weighted amount.</summary>
    public string WeightedAmount { get; set; } = "0.00";

    /// <summary>Gets or sets the quota.</summary>
    public string QuotaAmount { get; set; } = "0.00";

    /// <summary>Gets or sets won over quota.</summary>
    public string AttainmentPercent { get; set; } = "0.00";

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the forecast is locked.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets when it was created.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets when it was changed.</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>Builds the answer of a forecast.</summary>
    /// <param name="forecast">The forecast.</param>
    /// <returns>The answer.</returns>
    public static CrmForecastDto From(CrmSalesForecast forecast)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        return new CrmForecastDto
        {
            Id = forecast.Id,
            Period = forecast.Period,
            UserId = forecast.UserId,
            Currency = forecast.Currency,
            PipelineAmount = CrmText.Money(forecast.PipelineAmount),
            BestCaseAmount = CrmText.Money(forecast.BestCaseAmount),
            CommitAmount = CrmText.Money(forecast.CommitAmount),
            ClosedAmount = CrmText.Money(forecast.ClosedAmount),
            WeightedAmount = CrmText.Money(forecast.WeightedAmount),
            QuotaAmount = CrmText.Money(forecast.QuotaAmount),
            AttainmentPercent = CrmText.Money(forecast.AttainmentPercent),
            Status = forecast.Status,
            IsLocked = string.Equals(forecast.Status, "locked", StringComparison.Ordinal),
            CreatedAt = forecast.CreatedAt,
            UpdatedAt = forecast.UpdatedAt,
        };
    }
}
