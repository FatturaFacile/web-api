// <copyright file="GiveRegisterContractNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Records that notice was given, which stops the automatic renewal.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="NoticeGivenAt">The day the notice was given, never in the future; now when null.</param>
public sealed record GiveRegisterContractNoticeCommand(string Kind, Guid ContractId, Optional<DateOnly?> NoticeGivenAt) : ICommand<RegisterContractDto>;
