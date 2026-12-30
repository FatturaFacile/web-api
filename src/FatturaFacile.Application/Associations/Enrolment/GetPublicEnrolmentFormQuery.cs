// <copyright file="GetPublicEnrolmentFormQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Reads a public enrolment form.</summary>
/// <param name="Token">The public token.</param>
public sealed record GetPublicEnrolmentFormQuery(string Token) : IRequest<PublicEnrolmentFormDto>;
