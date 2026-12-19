// <copyright file="DeletePayrollAgreementLevelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes a level of a collective agreement (soft delete).</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="LevelId">The level.</param>
public sealed record DeletePayrollAgreementLevelCommand(Guid AgreementId, Guid LevelId) : ICommand<Unit>, ITransactionalRequest;
