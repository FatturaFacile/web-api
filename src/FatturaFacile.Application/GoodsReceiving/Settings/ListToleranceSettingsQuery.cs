// <copyright file="ListToleranceSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Lists the tolerance settings ("GET /api/v1/goods-receipts/tolerance-settings").
/// </summary>
public sealed record ListToleranceSettingsQuery : IQuery<ToleranceSettingsResult>;
