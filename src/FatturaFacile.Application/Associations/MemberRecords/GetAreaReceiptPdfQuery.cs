// <copyright file="GetAreaReceiptPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Renders a receipt as PDF.</summary>
/// <param name="AreaToken">The X-Area-Token header.</param>
/// <param name="ReceiptId">The receipt.</param>
public sealed record GetAreaReceiptPdfQuery(string? AreaToken, Guid ReceiptId) : IRequest<AssociationFileDto>;
