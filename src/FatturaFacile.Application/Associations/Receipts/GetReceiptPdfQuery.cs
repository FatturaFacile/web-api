// <copyright file="GetReceiptPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Receipts;

/// <summary>A fee receipt as PDF, for the staff.</summary>
/// <param name="Id">The receipt.</param>
public sealed record GetReceiptPdfQuery(Guid Id) : IRequest<AssociationFileDto>;
