// <copyright file="GetReceiptFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Downloads the file of a receipt.</summary>
/// <param name="Id">The receipt.</param>
public sealed record GetReceiptFileQuery(Guid Id) : IRequest<ExpenseReceiptFile>;
