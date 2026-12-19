// <copyright file="ConfirmReimbursementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Confirms that an approved or posted expense report was reimbursed (finance).</summary>
/// <param name="Id">The report.</param>
public sealed record ConfirmReimbursementCommand(Guid Id) : ICommand<ExpenseClaimDto>, ITransactionalRequest;
