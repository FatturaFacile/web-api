// <copyright file="ListOmniConsentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The consents of the company, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="PhoneE164">Only of this number, in any usual writing.</param>
/// <param name="ContactId">Only of this contact.</param>
public sealed record ListOmniConsentsQuery(GridRequest Grid, string? PhoneE164, Guid? ContactId) : IRequest<GridResult<OmniConsentDto>>;
