// <copyright file="SyncEbillCustomerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Verifies the eBill enrollment of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="ForceRefresh">Whether cached answers are ignored.</param>
public sealed record SyncEbillCustomerCommand(Guid CustomerId, bool ForceRefresh) : IRequest<EbillCustomerSyncDto>;
