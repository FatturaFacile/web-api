// <copyright file="ContractAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// An alert of a contract as the API returns it (Laravel "ContractAlertResource").
/// </summary>
/// <param name="Id">The alert.</param>
/// <param name="ContractKind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="AlertType">The kind of alert.</param>
/// <param name="DueOn">The day the alert is about.</param>
/// <param name="Status">The state: open or acknowledged.</param>
/// <param name="IsAcknowledged">Whether the alert was acknowledged.</param>
/// <param name="ContractNumber">The number of the contract, when it is known.</param>
/// <param name="ContractTitle">The title of the contract, when it is known.</param>
/// <param name="AcknowledgedAt">When the alert was acknowledged.</param>
public sealed record ContractAlertDto(
    Guid Id,
    string ContractKind,
    Guid ContractId,
    string AlertType,
    DateOnly DueOn,
    string Status,
    bool IsAcknowledged,
    string? ContractNumber,
    string? ContractTitle,
    DateTime? AcknowledgedAt);
