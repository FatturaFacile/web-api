// <copyright file="CreateSelfBillingRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Creates a draft run and claims its sources.</summary>
/// <param name="Input">The input.</param>
public sealed record CreateSelfBillingRunCommand(SelfBillingRunInput Input) : IRequest<SelfBillingRunDto>;
