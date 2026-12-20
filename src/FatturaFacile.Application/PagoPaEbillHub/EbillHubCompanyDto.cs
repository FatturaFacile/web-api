// <copyright file="EbillHubCompanyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>A company a biller profile can be bound to.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="LegalName">The legal name.</param>
public sealed record EbillHubCompanyDto(Guid Id, string Code, string LegalName);
