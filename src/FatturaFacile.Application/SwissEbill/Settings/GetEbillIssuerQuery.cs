// <copyright file="GetEbillIssuerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Reads one issuer.
/// </summary>
/// <param name="Id">The issuer.</param>
public sealed record GetEbillIssuerQuery(Guid Id) : IRequest<EbillSettingDto>;
