// <copyright file="ActOnSelfBillingRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>A step of a run: generate, regenerate, issue, cancel or sdi-outcome.</summary>
/// <param name="Id">The id.</param>
/// <param name="Step">The step.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Outcome">The outcome.</param>
/// <param name="Message">The message.</param>
public sealed record ActOnSelfBillingRunCommand(Guid Id, string Step, string? Reason, string? Outcome, string? Message) : IRequest<SelfBillingRunDto>;
