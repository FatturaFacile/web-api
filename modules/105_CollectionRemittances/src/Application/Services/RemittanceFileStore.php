<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use Illuminate\Support\Facades\Storage;
use Modules\CollectionRemittances\Domain\Data\GeneratedArtifact;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * Private storage of the generated bank files and of the signed mandate documents (the `local` disk, never public).
 */
final class RemittanceFileStore
{
    private const string DISK = 'local';

    public function storeArtifact(string $tenantId, string $batchId, GeneratedArtifact $artifact): string
    {
        $path = "collection-remittances/{$tenantId}/batches/{$batchId}/{$artifact->fileName}";
        Storage::disk(self::DISK)->put($path, $artifact->content);

        return $path;
    }

    public function storeMandateDocument(string $tenantId, string $mandateId, string $originalName, string $content): string
    {
        $safe = preg_replace('/[^A-Za-z0-9._-]/', '_', $originalName) ?: 'mandate.pdf';
        $path = "collection-remittances/{$tenantId}/mandates/{$mandateId}/{$safe}";
        Storage::disk(self::DISK)->put($path, $content);

        return $path;
    }

    public function read(?string $path): string
    {
        if ($path === null || ! Storage::disk(self::DISK)->exists($path)) {
            throw CollectionException::because('file_not_found', [], 404);
        }

        return (string) Storage::disk(self::DISK)->get($path);
    }
}
