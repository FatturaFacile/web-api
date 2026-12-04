<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;

/**
 * Keeps the files that come from Aruba (original XML or P7M, ZIP and PDD packages, archives) under a per-tenant folder of the configured disk.
 */
final class ArubaFileStore
{
    public function put(string $tenantId, string $folder, string $filename, string $content): string
    {
        $path = trim((string) config('aruba_einvoicing.storage_path', 'aruba'), '/')."/{$tenantId}/{$folder}/".$this->safeName($filename);

        Storage::disk($this->disk())->put($path, $content);

        return $path;
    }

    public function get(?string $path): ?string
    {
        if ($path === null || $path === '' || ! Storage::disk($this->disk())->exists($path)) {
            return null;
        }

        return Storage::disk($this->disk())->get($path);
    }

    public function exists(?string $path): bool
    {
        return $path !== null && $path !== '' && Storage::disk($this->disk())->exists($path);
    }

    /**
     * File names come from the SDI: only a plain base name is kept, never a path.
     */
    public function safeName(string $filename): string
    {
        $name = Str::of(basename(str_replace('\\', '/', $filename)))->replaceMatches('/[^A-Za-z0-9._-]/', '_')->toString();

        return $name === '' || $name === '.' || $name === '..' ? 'file' : $name;
    }

    private function disk(): string
    {
        return (string) config('aruba_einvoicing.storage_disk', 'local');
    }
}
