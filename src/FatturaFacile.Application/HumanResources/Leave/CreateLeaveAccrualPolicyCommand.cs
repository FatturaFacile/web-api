// <copyright file="CreateLeaveAccrualPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Creates an accrual policy.</summary>
public sealed record CreateLeaveAccrualPolicyCommand : LeaveAccrualPolicyFields, ICommand<LeaveAccrualPolicyDto>, ITransactionalRequest;
