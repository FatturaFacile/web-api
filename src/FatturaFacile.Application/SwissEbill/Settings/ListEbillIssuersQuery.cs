// <copyright file="ListEbillIssuersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Lists the issuers of the company, the default one first.
/// </summary>
public sealed record ListEbillIssuersQuery : IRequest<IReadOnlyList<EbillSettingDto>>;
