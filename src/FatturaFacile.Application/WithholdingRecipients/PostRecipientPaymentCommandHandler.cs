// <copyright file="PostRecipientPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="PostRecipientPaymentCommand"/>.</summary>
/// <param name="poster">The poster.</param>
/// <param name="views">The responses.</param>
public sealed class PostRecipientPaymentCommandHandler(RecipientPaymentPoster poster, RecipientSettlementViews views)
    : IRequestHandler<PostRecipientPaymentCommand, RecipientSettlementDto>
{
    /// <inheritdoc/>
    public Task<RecipientSettlementDto> Handle(PostRecipientPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientSettlementDto> HandleCoreAsync(PostRecipientPaymentCommand request, CancellationToken cancellationToken)
    {
        var (settlement, profile) = await poster.PostAsync(request.Payment, "recipient_profile_id", cancellationToken).ConfigureAwait(false);
        return views.Present(settlement, profile);
    }
}
