// <copyright file="ListUsTaxExemptionCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Lists the exemption certificates of the tenant by state and issue day, optionally of one customer or one state (Laravel
/// "UsTaxExemptionCertificateController@index").
/// </summary>
/// <param name="ContactId">The customer to keep, or <see langword="null"/>.</param>
/// <param name="State">The state code to keep, or <see langword="null"/>.</param>
public sealed record ListUsTaxExemptionCertificatesQuery(Guid? ContactId = null, string? State = null) : IQuery<IReadOnlyList<UsTaxExemptionCertificateDto>>;
