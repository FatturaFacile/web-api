// <copyright file="GetSwissVatConfigQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Reads the Swiss VAT configuration of the tenant ("GET /api/v1/swiss-vat/config"); the defaults when none was saved.
/// </summary>
public sealed record GetSwissVatConfigQuery : IQuery<SwissVatSettingsDto>;
