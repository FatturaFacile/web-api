import os

os.chdir(r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Rfqs")
HEAD = '// <copyright file="{n}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'


def w(name, body):
    open(name + ".cs", "w", encoding="utf-8").write(HEAD.format(n=name) + body)


w("StoredRfqFile", """namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// A file written by an <see cref="IRfqAttachmentStore"/>.
/// </summary>
/// <param name="Path">The storage path (opaque to the callers).</param>
/// <param name="Sha256">The lowercase hexadecimal SHA-256 hash of the content.</param>
public sealed record StoredRfqFile(string Path, string Sha256);
""")
w("IRfqAttachmentStore", """namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// The storage of the files attached to requests for quotation. The default implementation writes to the local disk; a cloud
/// store can replace it by registering its own implementation before AddBuying.
/// </summary>
public interface IRfqAttachmentStore
{
    /// <summary>
    /// Stores a file.
    /// </summary>
    /// <param name="tenantId">The owning tenant.</param>
    /// <param name="rfqId">The request.</param>
    /// <param name="content">The bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where the file went and its hash.</returns>
    public Task<StoredRfqFile> SaveAsync(Guid? tenantId, Guid rfqId, byte[] content, CancellationToken cancellationToken);

    /// <summary>
    /// Reads a stored file.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes, or <see langword="null"/> when the file is gone.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a stored file; a missing file is not an error.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task completing when the file is gone.</returns>
    public Task DeleteAsync(string path, CancellationToken cancellationToken);
}
""")
w("LocalDiskRfqAttachmentStore", """using System.Security.Cryptography;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// The default <see cref="IRfqAttachmentStore"/>: files are written under a root folder as tenant/rfq/random-guid.bin, so a
/// client-supplied name never reaches the file system.
/// </summary>
/// <param name="root">The root folder; defaults to "storage/rfq-attachments" next to the application.</param>
public sealed class LocalDiskRfqAttachmentStore(string? root = null) : IRfqAttachmentStore
{
    private readonly string _root = Path.GetFullPath(root ?? Path.Combine(AppContext.BaseDirectory, "storage", "rfq-attachments"));

    /// <inheritdoc/>
    public async Task<StoredRfqFile> SaveAsync(Guid? tenantId, Guid rfqId, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        var relative = Path.Combine((tenantId ?? Guid.Empty).ToString("N"), rfqId.ToString("N"), Guid.NewGuid().ToString("N") + ".bin");
        var full = Path.Combine(_root, relative);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await File.WriteAllBytesAsync(full, content, cancellationToken).ConfigureAwait(false);
        return new StoredRfqFile(relative, Convert.ToHexStringLower(SHA256.HashData(content)));
    }

    /// <inheritdoc/>
    public async Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        return full is not null && File.Exists(full) ? await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false) : null;
    }

    /// <inheritdoc/>
    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        if (full is not null && File.Exists(full))
        {
            File.Delete(full);
        }

        return Task.CompletedTask;
    }

    private string? Resolve(string path)
    {
        var full = Path.GetFullPath(Path.Combine(_root, path));
        return full.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? full : null;
    }
}
""")
w("StoreRfqAttachmentCommand", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Attaches a file to a request for quotation.
/// </summary>
/// <param name="RfqId">The request identifier.</param>
/// <param name="FileName">The original file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="Content">The file bytes.</param>
/// <param name="IsVisibleToSuppliers">Whether invited suppliers can download it.</param>
public sealed record StoreRfqAttachmentCommand(Guid RfqId, string? FileName, string? MimeType, byte[]? Content, bool IsVisibleToSuppliers = true)
    : ICommand<RfqAttachmentDto>, ITransactionalRequest;
""")
w("StoreRfqAttachmentCommandValidator", """using FluentValidation;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Validates <see cref="StoreRfqAttachmentCommand"/>: a named, non-empty file of at most 10 MB.
/// </summary>
public sealed class StoreRfqAttachmentCommandValidator : AbstractValidator<StoreRfqAttachmentCommand>
{
    /// <summary>The largest accepted file, in bytes.</summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    /// <summary>
    /// Initializes a new instance of the <see cref="StoreRfqAttachmentCommandValidator"/> class.
    /// </summary>
    public StoreRfqAttachmentCommandValidator()
    {
        _ = RuleFor(c => c.Content)
            .Must(content => content is { Length: > 0 })
            .WithMessage("The file field is required.")
            .Must(content => content is null || content.Length <= MaxBytes)
            .WithMessage("The file must not be greater than 10 MB.")
            .OverridePropertyName("file");
        _ = RuleFor(c => c.FileName)
            .NotEmpty()
            .WithMessage("The file name is required.")
            .MaximumLength(255)
            .WithMessage("The file name must not be greater than 255 characters.")
            .OverridePropertyName("file");
    }
}
""")
w("StoreRfqAttachmentCommandHandler", """using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="StoreRfqAttachmentCommand"/>: a cancelled request takes no more files.
/// </summary>
/// <param name="rfqs">The request repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="store">The file store.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StoreRfqAttachmentCommandHandler(
    IRepository<Rfq> rfqs,
    IRepository<RfqAttachment> attachments,
    IRfqAttachmentStore store,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<StoreRfqAttachmentCommand, RfqAttachmentDto>
{
    /// <summary>
    /// The code of the refusal to attach a file to a cancelled request.
    /// </summary>
    public const string CancelledCode = "rfq_cancelled";

    /// <inheritdoc/>
    public Task<RfqAttachmentDto> Handle(StoreRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqAttachmentDto> HandleCoreAsync(StoreRfqAttachmentCommand command, CancellationToken cancellationToken)
    {
        var rfq = await rfqs.GetByIdAsync(command.RfqId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Rfq), command.RfqId);
        if (StatusMatch.Is(rfq.Status, RfqStatuses.Cancelled))
        {
            throw new BusinessRuleViolationException(CancelledCode, "A cancelled request takes no more files.");
        }

        var content = command.Content!;
        var stored = await store.SaveAsync(rfq.TenantId ?? tenants.TenantId, rfq.Id, content, cancellationToken).ConfigureAwait(false);
        var name = Path.GetFileName(command.FileName!.Trim());
        var mime = string.IsNullOrWhiteSpace(command.MimeType) ? "application/octet-stream" : command.MimeType;
        var attachment = new RfqAttachment(rfq.Id, name, mime, content.LongLength, stored.Path, stored.Sha256);
        attachment.AssignTenant(rfq.TenantId ?? tenants.TenantId);
        attachment.SetVisibility(command.IsVisibleToSuppliers);
        await attachments.AddAsync(attachment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RfqAssembler.Map(attachment);
    }
}
""")
w("UpdateRfqAttachmentCommand", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Changes whether suppliers can see an attachment.
/// </summary>
/// <param name="RfqId">The request identifier.</param>
/// <param name="AttachmentId">The attachment identifier.</param>
/// <param name="IsVisibleToSuppliers">The new visibility.</param>
public sealed record UpdateRfqAttachmentCommand(Guid RfqId, Guid AttachmentId, bool? IsVisibleToSuppliers) : ICommand<RfqAttachmentDto>, ITransactionalRequest;
""")
w("UpdateRfqAttachmentCommandValidator", """using FluentValidation;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Validates <see cref="UpdateRfqAttachmentCommand"/>: the visibility is required.
/// </summary>
public sealed class UpdateRfqAttachmentCommandValidator : AbstractValidator<UpdateRfqAttachmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRfqAttachmentCommandValidator"/> class.
    /// </summary>
    public UpdateRfqAttachmentCommandValidator() =>
        _ = RuleFor(c => c.IsVisibleToSuppliers)
            .NotNull()
            .WithMessage("The is visible to suppliers field is required.")
            .OverridePropertyName("is_visible_to_suppliers");
}
""")
w("UpdateRfqAttachmentCommandHandler", """using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="UpdateRfqAttachmentCommand"/>.
/// </summary>
/// <param name="attachments">The attachment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRfqAttachmentCommandHandler(IRepository<RfqAttachment> attachments, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRfqAttachmentCommand, RfqAttachmentDto>
{
    /// <inheritdoc/>
    public Task<RfqAttachmentDto> Handle(UpdateRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqAttachmentDto> HandleCoreAsync(UpdateRfqAttachmentCommand command, CancellationToken cancellationToken)
    {
        var attachment = (await attachments.ListAsync(a => a.Id == command.AttachmentId && a.RfqId == command.RfqId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(RfqAttachment), command.AttachmentId);
        attachment.SetVisibility(command.IsVisibleToSuppliers!.Value);
        attachments.Update(attachment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RfqAssembler.Map(attachment);
    }
}
""")
w("DownloadRfqAttachmentQuery", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Downloads an attachment of a request.
/// </summary>
/// <param name="RfqId">The request identifier.</param>
/// <param name="AttachmentId">The attachment identifier.</param>
public sealed record DownloadRfqAttachmentQuery(Guid RfqId, Guid AttachmentId) : IQuery<RfqAttachmentFile>;
""")
w("DownloadRfqAttachmentQueryHandler", """using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="DownloadRfqAttachmentQuery"/>.
/// </summary>
/// <param name="attachments">The attachment repository.</param>
/// <param name="store">The file store.</param>
public sealed class DownloadRfqAttachmentQueryHandler(IRepository<RfqAttachment> attachments, IRfqAttachmentStore store)
    : IRequestHandler<DownloadRfqAttachmentQuery, RfqAttachmentFile>
{
    /// <inheritdoc/>
    public Task<RfqAttachmentFile> Handle(DownloadRfqAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqAttachmentFile> HandleCoreAsync(DownloadRfqAttachmentQuery query, CancellationToken cancellationToken)
    {
        var attachment = (await attachments.ListAsync(a => a.Id == query.AttachmentId && a.RfqId == query.RfqId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(RfqAttachment), query.AttachmentId);
        var content = await store.ReadAsync(attachment.StoragePath, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RfqAttachment), query.AttachmentId);
        return new RfqAttachmentFile(content, attachment.FileName, attachment.MimeType);
    }
}
""")
w("DeleteRfqAttachmentCommand", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Deletes an attachment of a request and its file.
/// </summary>
/// <param name="RfqId">The request identifier.</param>
/// <param name="AttachmentId">The attachment identifier.</param>
public sealed record DeleteRfqAttachmentCommand(Guid RfqId, Guid AttachmentId) : ICommand<bool>, ITransactionalRequest;
""")
w("DeleteRfqAttachmentCommandHandler", """using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="DeleteRfqAttachmentCommand"/>.
/// </summary>
/// <param name="attachments">The attachment repository.</param>
/// <param name="store">The file store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRfqAttachmentCommandHandler(IRepository<RfqAttachment> attachments, IRfqAttachmentStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRfqAttachmentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRfqAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRfqAttachmentCommand command, CancellationToken cancellationToken)
    {
        var attachment = (await attachments.ListAsync(a => a.Id == command.AttachmentId && a.RfqId == command.RfqId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(RfqAttachment), command.AttachmentId);
        attachments.Remove(attachment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await store.DeleteAsync(attachment.StoragePath, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
""")
print("ok")
