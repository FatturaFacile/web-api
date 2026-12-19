// <copyright file="SavePayrollAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Creates a collective agreement, or changes one when the identifier is given; the values that are not sent stay as they are.</summary>
public sealed record SavePayrollAgreementCommand : PayrollAgreementFields, ICommand<PayrollCollectiveAgreementDto>, ITransactionalRequest
{
    /// <summary>Gets the agreement to change, none to create one.</summary>
    public Guid? Id { get; init; }
}
