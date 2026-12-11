// <copyright file="GetReverseLogisticsConfigQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Gets the reverse logistics configuration ("GET /api/v1/returns/reverse-logistics/config").
/// </summary>
public sealed record GetReverseLogisticsConfigQuery : IQuery<ReverseLogisticsConfigDto>;
