// <copyright file="RunChildcareBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Bills the fees of a month to every child, once per child.</summary>
/// <param name="Period">The month, yyyy-MM.</param>
/// <param name="Date">The date of the invoices.</param>
public sealed record RunChildcareBillingCommand(string? Period, DateOnly? Date) : IRequest<ChildcareBillingRunDto>;
