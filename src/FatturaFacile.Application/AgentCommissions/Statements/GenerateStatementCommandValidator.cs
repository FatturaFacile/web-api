// <copyright file="GenerateStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Validates <see cref="GenerateStatementCommand"/>.
/// </summary>
public sealed class GenerateStatementCommandValidator : StatementPeriodFieldsValidator<GenerateStatementCommand>;
