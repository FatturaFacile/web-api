// <copyright file="ExportSubjectDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Privacy.Compliance.Subjects;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Exports the portable dossier of a contact or employee ("GET /api/v1/settings/privacy/portability/{subjectType}/{subjectId}").
/// </summary>
/// <param name="SubjectType">The kind of subject ("contact" or "employee").</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="IpAddress">The IP address of the caller, written to the sensitive access log.</param>
public sealed record ExportSubjectDossierCommand(string SubjectType, Guid SubjectId, string? IpAddress) : ICommand<SubjectDossierDto>, ITransactionalRequest;
