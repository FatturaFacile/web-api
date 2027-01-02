// <copyright file="DownloadAsnDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Prints the packing list or the SSCC labels of an incoming notice.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="Labels">Whether the SSCC labels are wanted instead of the packing list.</param>
/// <param name="Sscc">The only unit to print.</param>
public sealed record DownloadAsnDocumentQuery(
    Guid Id,
    bool Labels,
    string? Sscc) : IRequest<RfqFile>;
