// <copyright file="DownloadSelfBillingRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>A stored file of a run: xml, pdf or json.</summary>
/// <param name="Id">The id.</param>
/// <param name="Format">The format.</param>
public sealed record DownloadSelfBillingRunQuery(Guid Id, string Format) : IRequest<RfqFile>;
