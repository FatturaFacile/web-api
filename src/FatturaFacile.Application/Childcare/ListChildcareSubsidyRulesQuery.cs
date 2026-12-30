// <copyright file="ListChildcareSubsidyRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the subsidy rules by canton, newest first.</summary>
public sealed record ListChildcareSubsidyRulesQuery : IRequest<IReadOnlyList<ChildcareSubsidyRuleDto>>;
