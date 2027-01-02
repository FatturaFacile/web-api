// <copyright file="DownloadOwnSelfBillingDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The XML or PDF of an issued document of the signed-in supplier.</summary>
/// <param name="Token">The token.</param>
/// <param name="Id">The id.</param>
/// <param name="Format">The format.</param>
public sealed record DownloadOwnSelfBillingDocumentQuery(string? Token, Guid Id, string Format) : IRequest<RfqFile>;
