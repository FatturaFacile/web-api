// <copyright file="AssignRecoveryCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Sets the owners of a recovery case.
/// </summary>
/// <param name="Id">The case.</param>
/// <param name="AssignedAccountManagerId">The account manager.</param>
/// <param name="AssignedSupportLeadId">The support lead.</param>
public sealed record AssignRecoveryCaseCommand(Guid Id, Guid? AssignedAccountManagerId, Guid? AssignedSupportLeadId)
    : IRequest<RecoveryCaseDto>;
