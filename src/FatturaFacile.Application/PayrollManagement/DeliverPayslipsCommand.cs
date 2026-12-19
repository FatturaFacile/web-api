// <copyright file="DeliverPayslipsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Hands the payslips of a closed payroll run to the employees.</summary>
/// <param name="Id">The run.</param>
public sealed record DeliverPayslipsCommand(Guid Id) : ICommand<IReadOnlyList<PayslipDeliveryDto>>, ITransactionalRequest;
