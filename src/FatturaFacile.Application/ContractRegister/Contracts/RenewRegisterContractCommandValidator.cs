// <copyright file="RenewRegisterContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Validates <see cref="RenewRegisterContractCommand"/>: the new end date is optional and its format is checked while the body is read; the
/// rules that depend on the contract (the status, the renewal term, the new end after the current one) answer 409 from the handler.
/// </summary>
public sealed class RenewRegisterContractCommandValidator : AbstractValidator<RenewRegisterContractCommand>;
