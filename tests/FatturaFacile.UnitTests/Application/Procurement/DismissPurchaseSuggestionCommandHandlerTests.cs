// <copyright file="DismissPurchaseSuggestionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DismissPurchaseSuggestionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_DismissesAnOpenSuggestion()
    {
        var suggestion = _harness.AddSuggestion();

        var dto = await _harness.Send(new DismissPurchaseSuggestionCommand(suggestion.Id));

        Assert.Equal(PurchaseSuggestionStatuses.Dismissed, dto.Status);
        Assert.Equal(PurchaseSuggestionStatuses.Dismissed, suggestion.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnUnknownSuggestionIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DismissPurchaseSuggestionCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_AClosedSuggestionIsARuleViolation()
    {
        var suggestion = _harness.AddSuggestion();
        suggestion.Convert(Guid.NewGuid());

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new DismissPurchaseSuggestionCommand(suggestion.Id)));

        Assert.Equal("Only an open suggestion can be dismissed.", Assert.Single(exception.Errors["status"]));
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<DismissPurchaseSuggestionCommand, PurchaseSuggestionDto>().Handle(null!, CancellationToken.None));
}
