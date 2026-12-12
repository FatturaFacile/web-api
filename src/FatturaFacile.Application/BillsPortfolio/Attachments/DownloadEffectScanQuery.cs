// <copyright file="DownloadEffectScanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>Reads a stored scan.</summary>
/// <param name="EffectId">The effect.</param>
/// <param name="ScanId">The scan.</param>
public sealed record DownloadEffectScanQuery(Guid EffectId, Guid ScanId) : IQuery<ScanFile>;
