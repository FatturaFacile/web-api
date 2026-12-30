// <copyright file="KpiDataDictionary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The data of a widget, keyed by the snake_case names the client reads.</summary>
public sealed class KpiDataDictionary() : Dictionary<string, object?>(StringComparer.Ordinal);
