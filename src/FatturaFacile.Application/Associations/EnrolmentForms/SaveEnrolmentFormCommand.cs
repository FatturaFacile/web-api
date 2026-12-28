// <copyright file="SaveEnrolmentFormCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Creates or updates an enrolment form.</summary>
/// <param name="Id">The form to update; <see langword="null"/> to create.</param>
/// <param name="Fields">The values.</param>
public sealed record SaveEnrolmentFormCommand(
    Guid? Id,
    EnrolmentFormFields Fields) : IRequest<EnrolmentFormDto>;
