// <copyright file="UpdateLeaveAccrualPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Changes an accrual policy; months already accrued are not recalculated.</summary>
public sealed record UpdateLeaveAccrualPolicyCommand : LeaveAccrualPolicyFields, ICommand<LeaveAccrualPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the policy.</summary>
    public Guid Id { get; init; }
}
