// <copyright file="JoinClassroomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Enrolls the caller in the cohort of the tenant with the join code; joining twice is harmless.
/// </summary>
/// <param name="JoinCode">The code.</param>
public sealed record JoinClassroomCommand(string? JoinCode) : ICommand<ClassroomEnrollmentDto>, ITransactionalRequest;
