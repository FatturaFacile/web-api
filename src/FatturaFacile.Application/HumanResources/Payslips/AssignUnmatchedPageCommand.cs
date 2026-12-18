// <copyright file="AssignUnmatchedPageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Gives a page that was not recognised to an employee.</summary>
public sealed record AssignUnmatchedPageCommand : ICommand<DocumentDeliveryDto>, ITransactionalRequest
{
    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the page.</summary>
    public Optional<int?> Page { get; init; }
}
