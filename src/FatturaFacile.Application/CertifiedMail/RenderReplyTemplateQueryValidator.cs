// <copyright file="RenderReplyTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Validates <see cref="RenderReplyTemplateQuery"/>.</summary>
public sealed class RenderReplyTemplateQueryValidator : AbstractValidator<RenderReplyTemplateQuery>
{
    /// <summary>Initializes a new instance of the <see cref="RenderReplyTemplateQueryValidator"/> class.</summary>
    /// <param name="messages">The messages of the company.</param>
    public RenderReplyTemplateQueryValidator(IRepository<CertifiedMessage> messages)
    {
        _ = RuleFor(q => q.MessageId).NotNull().OverridePropertyName("message_id");
        _ = RuleFor(q => q.MessageId)
            .MustAsync((id, cancellationToken) => messages.AnyAsync(m => m.Id == id!.Value, cancellationToken))
            .WithMessage("The selected message id is invalid.").OverridePropertyName("message_id")
            .When(q => q.MessageId is not null);
    }
}
