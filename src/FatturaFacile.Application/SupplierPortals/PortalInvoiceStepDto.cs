// <copyright file="PortalInvoiceStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A step of the way of an invoice.</summary>
/// <param name="Step">The step.</param>
/// <param name="Reached">Whether it was reached.</param>
/// <param name="At">When.</param>
public sealed record PortalInvoiceStepDto(string Step, bool Reached, DateTime? At);
