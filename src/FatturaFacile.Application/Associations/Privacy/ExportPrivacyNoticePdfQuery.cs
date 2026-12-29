// <copyright file="ExportPrivacyNoticePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Prints the privacy notice of an activity.</summary>
/// <param name="ActivityId">The version.</param>
public sealed record ExportPrivacyNoticePdfQuery(Guid ActivityId) : IRequest<AssociationFileDto>;
