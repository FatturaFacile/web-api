// <copyright file="HitlReviewValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// The rules of the decision of a reviewer: the notes are at most 2000 characters.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class HitlReviewValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : HitlReviewFields
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HitlReviewValidator{TCommand}"/> class.
    /// </summary>
    protected HitlReviewValidator()
    {
        Text(c => c.Notes, "notes", AiAuditLog.NotesMaxLength);
    }
}
