// <copyright file="GetEnrolmentFormQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Reads one enrolment form with its documents.</summary>
/// <param name="Id">The form.</param>
public sealed record GetEnrolmentFormQuery(
    Guid Id) : IRequest<EnrolmentFormDto>;
