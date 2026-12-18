// <copyright file="FileSystemExpenseReceiptStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.ProjectManagement;

/// <summary>Keeps the receipts of expense lines in a directory of the file system.</summary>
/// <param name="options">The storage options.</param>
public sealed class FileSystemExpenseReceiptStore(IOptions<ExpenseReceiptStorageOptions> options) : IExpenseReceiptStore
{
    /// <inheritdoc/>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return File.WriteAllBytesAsync(full, content.ToArray(), cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        return File.Exists(full) ? await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false) : null;
    }

    /// <inheritdoc/>
    public Task DeleteAsync(string path)
    {
        var full = Resolve(path);
        if (File.Exists(full))
        {
            File.Delete(full);
        }

        return Task.CompletedTask;
    }

    private string Resolve(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var configured = options.Value.Directory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "project-expense-receipts") : configured);
        var full = Path.GetFullPath(Path.Combine(root, path));
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? full
            : throw new InvalidOperationException("The file path leaves the storage directory.");
    }
}
