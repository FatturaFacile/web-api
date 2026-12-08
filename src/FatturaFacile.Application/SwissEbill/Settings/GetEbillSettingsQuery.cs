// <copyright file="GetEbillSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Reads the default issuer of the company, creating it on first use.
/// </summary>
public sealed record GetEbillSettingsQuery : IRequest<EbillSettingDto>, ITransactionalRequest;
