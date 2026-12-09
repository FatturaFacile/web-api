// <copyright file="PrepareSelfBillingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Validates <see cref="PrepareSelfBillingCommand"/> (the Laravel "SelfBillingRequest"): the date is optional and must be a valid
/// day, which the reader of the body already checks, so nothing else is refused here.
/// </summary>
public sealed class PrepareSelfBillingCommandValidator : AbstractValidator<PrepareSelfBillingCommand>;
