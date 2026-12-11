// <copyright file="ContractStatusChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// One entry of the status history of a contract.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="FromStatus">The status before.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="Reason">Why.</param>
/// <param name="ChangedBy">The user who changed it; none when a job did.</param>
/// <param name="CreatedAt">When.</param>
public sealed record ContractStatusChangeDto(Guid Id, string? FromStatus, string ToStatus, string? Reason, Guid? ChangedBy, DateTime? CreatedAt);
