// <copyright file="ConvertedRequisitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A requisition after a conversion (Laravel "ConversionResultResource").
/// </summary>
/// <param name="Id">The requisition identifier.</param>
/// <param name="RequisitionNumber">The requisition number.</param>
/// <param name="Status">The status after the conversion ("partially_converted" or "converted").</param>
/// <param name="ConvertedAt">When the requisition was fully converted.</param>
public sealed record ConvertedRequisitionDto(Guid Id, string RequisitionNumber, string Status, DateTime? ConvertedAt);
