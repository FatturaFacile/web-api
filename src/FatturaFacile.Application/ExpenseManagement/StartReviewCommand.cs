// <copyright file="StartReviewCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Takes a submitted expense report under review (managers).</summary>
/// <param name="Id">The report.</param>
public sealed record StartReviewCommand(Guid Id) : ICommand<ExpenseClaimDto>, ITransactionalRequest;
