// <copyright file="SubmitOwnInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Uploads an invoice.</summary>
/// <param name="Bearer">The supplier session token.</param>
/// <param name="Input">The invoice.</param>
/// <param name="Client">The caller.</param>
public sealed record SubmitOwnInvoiceCommand(string? Bearer, PortalInvoiceInput Input, SupplierPortalClient Client) : IRequest<PortalInvoiceDetailDto>;
