// <copyright file="GetLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Gets the plan templates of the wizard with their installments.
/// </summary>
public sealed record GetLookupsQuery : IQuery<LookupsDto>;
