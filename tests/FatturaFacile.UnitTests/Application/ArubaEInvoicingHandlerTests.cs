// <copyright file="ArubaEInvoicingHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The branches of the Aruba handlers that the in-process Aruba service cannot reach over HTTP.</summary>
public sealed class ArubaEInvoicingHandlerTests
{
    private readonly Mock<IRepository<ArubaFinancialCommunication>> _communications = new();
    private readonly Mock<IArubaGateway> _gateway = new();
    private readonly Mock<IArubaFileStore> _store = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    /// <summary>When Aruba has no proof for an available one, the proof is not found and nothing is saved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proof_IsNotFoundWhenArubaHasNone()
    {
        var communication = new ArubaFinancialCommunication { RequestId = "R1", PddAvailable = true };
        _communications.Setup(r => r.GetByIdAsync(communication.Id, It.IsAny<CancellationToken>())).ReturnsAsync(communication);
        _gateway.Setup(g => g.GetFinancialCommunicationProofAsync("R1", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        var handler = new GetArubaFinancialCommunicationProofQueryHandler(_communications.Object, _gateway.Object, new ArubaFileStorage(_store.Object, _tenants.Object), _unitOfWork.Object);

        var failure = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetArubaFinancialCommunicationProofQuery(communication.Id), CancellationToken.None));

        Assert.Equal("aruba_pdd_not_available", failure.Code);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>A handler refuses a missing request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Handlers_RefuseAMissingRequest()
    {
        var handler = new GetArubaFinancialCommunicationProofQueryHandler(_communications.Object, _gateway.Object, new ArubaFileStorage(_store.Object, _tenants.Object), _unitOfWork.Object);

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
