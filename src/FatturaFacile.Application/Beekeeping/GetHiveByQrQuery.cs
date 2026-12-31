// <copyright file="GetHiveByQrQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The hive of a scanned QR code.
/// </summary>
/// <param name="Token">The QR token.</param>
public sealed record GetHiveByQrQuery(string Token) : IQuery<HiveDto>;
