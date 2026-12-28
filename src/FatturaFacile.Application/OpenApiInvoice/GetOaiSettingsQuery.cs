// <copyright file="GetOaiSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Shows the connection settings, creating the defaults on first use.</summary>
/// <param name="RequestBaseUrl">The address under which the API was reached.</param>
public sealed record GetOaiSettingsQuery(string RequestBaseUrl) : IRequest<OaiSettingDto>;
