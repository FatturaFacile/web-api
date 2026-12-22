// <copyright file="GetSelfInvoiceSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Gets the settings of the self-invoices of the company.</summary>
public sealed record GetSelfInvoiceSettingsQuery : IQuery<SelfInvoiceSettingDto>;
