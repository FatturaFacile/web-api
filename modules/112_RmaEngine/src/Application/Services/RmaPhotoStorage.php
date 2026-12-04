<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\RmaEngine\Application\Support\RmaError;

/**
 * Evidence photos of a return (customer upload from portal, e-commerce, POS or back office, and the defect photos of the warehouse scanner),
 * stored on the private disk under the folder of the company. The returned metadata is what lines and inspection logs keep.
 */
final class RmaPhotoStorage
{
    /**
     * @param  list<UploadedFile>  $files
     * @return list<array{path: string, name: string, mime: string, size: int, kind: string, uploaded_at: string}>
     */
    public function store(string $tenantId, array $files, string $kind): array
    {
        $stored = [];

        foreach ($files as $file) {
            $path = $file->storeAs('rma/'.$tenantId, Str::uuid7()->toString().'.'.($file->extension() ?: 'jpg'), 'local');

            $stored[] = [
                'path' => (string) $path,
                'name' => $file->getClientOriginalName(),
                'mime' => (string) $file->getMimeType(),
                'size' => (int) $file->getSize(),
                'kind' => $kind,
                'uploaded_at' => now()->toIso8601String(),
            ];
        }

        return $stored;
    }

    /**
     * Streams a stored photo; the path must belong to the folder of the active company.
     */
    public function read(string $tenantId, string $path): string
    {
        if (! str_starts_with($path, 'rma/'.$tenantId.'/') || str_contains($path, '..') || ! Storage::disk('local')->exists($path)) {
            throw RmaError::on('path', 'photo.not_found');
        }

        return Storage::disk('local')->path($path);
    }
}
