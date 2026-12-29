// <copyright file="AssignChildcareChildFeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Assigns a fee plan to a child.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="FeePlanId">The fee plan.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
public sealed record AssignChildcareChildFeeCommand(Guid ChildId, Guid? FeePlanId, DateOnly? ValidFrom, DateOnly? ValidTo) : IRequest<ChildcareChildFeeDto>;
