// <copyright file="MarkCommissionStatementPaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Records that an approved statement was paid ("POST /api/v1/invoicing/commission-statements/{id}/paid"); a manager only.
/// The payment itself and its entry belong to the treasury or to the payroll.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record MarkCommissionStatementPaidCommand(Guid Id) : ICommand<CommissionStatementDto>, ITransactionalRequest;
