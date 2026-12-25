// <copyright file="PostRecipientPaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="PostRecipientPaymentBatchCommand"/>; one refused payment rolls all of them back.</summary>
/// <param name="poster">The poster.</param>
/// <param name="views">The responses.</param>
public sealed class PostRecipientPaymentBatchCommandHandler(RecipientPaymentPoster poster, RecipientSettlementViews views)
    : IRequestHandler<PostRecipientPaymentBatchCommand, IReadOnlyList<RecipientSettlementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RecipientSettlementDto>> Handle(PostRecipientPaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RecipientSettlementDto>> HandleCoreAsync(PostRecipientPaymentBatchCommand request, CancellationToken cancellationToken)
    {
        var posted = new List<RecipientSettlementDto>();
        for (var index = 0; index < request.Items!.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"items.{index}.recipient_profile_id");
            var (settlement, profile) = await poster.PostAsync(request.Items[index], field, cancellationToken).ConfigureAwait(false);
            posted.Add(views.Present(settlement, profile));
        }

        return posted;
    }
}
