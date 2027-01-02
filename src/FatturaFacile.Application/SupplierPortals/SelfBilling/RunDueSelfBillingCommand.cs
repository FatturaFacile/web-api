// <copyright file="RunDueSelfBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Expires the ended agreements of the company and generates the runs that are due.</summary>
public sealed record RunDueSelfBillingCommand : IRequest<int>;
