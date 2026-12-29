// <copyright file="EnrolChildcareActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Enrols a child in an activity, within its capacity.</summary>
/// <param name="ActivityId">The activity.</param>
/// <param name="ChildId">The child.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
public sealed record EnrolChildcareActivityCommand(Guid ActivityId, Guid? ChildId, DateOnly? ValidFrom, DateOnly? ValidTo) : IRequest<ChildcareActivityEnrolmentDto>;
