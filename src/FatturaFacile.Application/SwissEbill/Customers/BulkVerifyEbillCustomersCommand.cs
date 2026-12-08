// <copyright file="BulkVerifyEbillCustomersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Verifies the selected customers, or all of them.
/// </summary>
/// <param name="CustomerIds">The customers, empty for all.</param>
/// <param name="ForceRefresh">Whether cached answers are ignored.</param>
public sealed record BulkVerifyEbillCustomersCommand(IReadOnlyList<Guid> CustomerIds, bool ForceRefresh) : IRequest<EbillBulkVerifyDto>;
