// <copyright file="ForecastingRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Forecasting;

/// <summary>Route constants of the forecasting endpoints.</summary>
public static class ForecastingRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/forecasting";

    /// <summary>The module that gates the endpoints.</summary>
    public const string Module = "forecasting";

    /// <summary>The module that gates writing thresholds to the warehouse.</summary>
    public const string WmsModule = "forecasting_wms";

    /// <summary>The prefix of the message keys.</summary>
    public const string Messages = "forecasting.message.";
}
