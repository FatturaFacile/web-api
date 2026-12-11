// <copyright file="DeleteReasonCodeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class DeleteReasonCodeCommandHandlerTests
{
    private readonly Mock<IRepository<ReturnReasonCode>> _reasons = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Handle_DeactivatesACodeAReturnUses()
    {
        var reason = new ReturnReasonCode("broken", "Broken");
        _ = _reasons.Setup(r => r.GetByIdAsync(reason.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reason);
        var idle = new Mock<IReasonCodeUsage>();
        _ = idle.Setup(u => u.IsInUseAsync("broken", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var busy = new Mock<IReasonCodeUsage>();
        _ = busy.Setup(u => u.IsInUseAsync("broken", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new DeleteReasonCodeCommandHandler(_reasons.Object, [idle.Object, busy.Object], _unitOfWork.Object);

        var result = await handler.Handle(new DeleteReasonCodeCommand(reason.Id), CancellationToken.None);

        Assert.False(result.Deleted);
        Assert.False(reason.IsActive);
        _reasons.Verify(r => r.Update(reason), Times.Once);
        _reasons.Verify(r => r.Remove(It.IsAny<ReturnReasonCode>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RemovesAnUnusedCode()
    {
        var reason = new ReturnReasonCode("broken", "Broken");
        _ = _reasons.Setup(r => r.GetByIdAsync(reason.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reason);
        var idle = new Mock<IReasonCodeUsage>();
        _ = idle.Setup(u => u.IsInUseAsync("broken", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var handler = new DeleteReasonCodeCommandHandler(_reasons.Object, [idle.Object], _unitOfWork.Object);

        var result = await handler.Handle(new DeleteReasonCodeCommand(reason.Id), CancellationToken.None);

        Assert.True(result.Deleted);
        Assert.True(reason.IsActive);
        _reasons.Verify(r => r.Remove(reason), Times.Once);
    }

    [Fact]
    public async Task Handle_RemovesACodeWhenNothingReportsUsage()
    {
        var reason = new ReturnReasonCode("broken", "Broken");
        _ = _reasons.Setup(r => r.GetByIdAsync(reason.Id, It.IsAny<CancellationToken>())).ReturnsAsync(reason);
        var handler = new DeleteReasonCodeCommandHandler(_reasons.Object, [], _unitOfWork.Object);

        var result = await handler.Handle(new DeleteReasonCodeCommand(reason.Id), CancellationToken.None);

        Assert.True(result.Deleted);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownCode()
    {
        var handler = new DeleteReasonCodeCommandHandler(_reasons.Object, [], _unitOfWork.Object);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteReasonCodeCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ReturnsErrors.ReasonNotFound, error.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
