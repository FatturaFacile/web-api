// <copyright file="GetPrivacyNoticeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Composes the privacy notice of an activity.</summary>
/// <param name="ActivityId">The version.</param>
public sealed record GetPrivacyNoticeQuery(Guid ActivityId) : IRequest<GeneratedPrivacyDocumentDto>;
