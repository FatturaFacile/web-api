// <copyright file="DeleteEnrolmentFormCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Deletes an enrolment form; its public link stops working.</summary>
/// <param name="Id">The form.</param>
public sealed record DeleteEnrolmentFormCommand(
    Guid Id) : IRequest;
