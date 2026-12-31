// <copyright file="ListChildcareFamilyInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the childcare invoices addressed to the guardian.</summary>
/// <param name="Token">The personal token of the guardian.</param>
public sealed record ListChildcareFamilyInvoicesQuery(string? Token) : IRequest<IReadOnlyList<ChildcareFamilyInvoiceDto>>;
