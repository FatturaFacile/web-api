// <copyright file="ListOmniTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The templates of the tenant by code and language.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="AccountId">Only of this account.</param>
/// <param name="LocaleCode">Only in this language.</param>
/// <param name="Category">Only of this category.</param>
/// <param name="ApprovalStatus">Only in this state.</param>
/// <param name="IsActive">Only active or inactive ones.</param>
public sealed record ListOmniTemplatesQuery(GridRequest Grid, Guid? AccountId, string? LocaleCode, string? Category, string? ApprovalStatus, bool? IsActive)
    : IRequest<GridResult<OmniTemplateDto>>;
