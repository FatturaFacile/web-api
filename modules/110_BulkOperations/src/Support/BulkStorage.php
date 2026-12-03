<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Support;

use Illuminate\Filesystem\FilesystemAdapter;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\BulkOperations\Models\BulkOperation;

/**
 * Private storage of the files of the bulk operations (uploads, chunk files, exports, error reports). Files live on the local disk
 * under `bulk-operations/{tenant}/{operation}/` so the streaming readers can open them by path; the directory is removed with the
 * operation.
 */
final class BulkStorage
{
    public const string Disk = 'local';

    public function disk(): FilesystemAdapter
    {
        return Storage::disk(self::Disk);
    }

    public function directory(BulkOperation $operation): string
    {
        return 'bulk-operations/'.($operation->tenant_id ?? 'global').'/'.$operation->id;
    }

    public function storeUpload(BulkOperation $operation, UploadedFile $file): string
    {
        $extension = strtolower($file->getClientOriginalExtension() ?: 'csv');
        $path = $this->directory($operation).'/source.'.$extension;
        $this->disk()->put($path, (string) file_get_contents($file->getRealPath()));

        return $path;
    }

    public function absolute(string $path): string
    {
        return $this->disk()->path($path);
    }

    public function exists(?string $path): bool
    {
        return $path !== null && $path !== '' && $this->disk()->exists($path);
    }

    public function put(string $path, string $contents): void
    {
        $this->disk()->put($path, $contents);
    }

    /**
     * Moves a finished local temporary file into the operation directory.
     */
    public function adopt(BulkOperation $operation, string $temporaryPath, string $name): string
    {
        $path = $this->directory($operation).'/'.$name;
        $this->disk()->makeDirectory($this->directory($operation));
        $stream = fopen($temporaryPath, 'rb');

        if ($stream !== false) {
            $this->disk()->put($path, $stream);
            fclose($stream);
        }

        @unlink($temporaryPath);

        return $path;
    }

    public function deleteDirectory(string $relative): void
    {
        $this->disk()->deleteDirectory($relative);
    }

    public function temporaryPath(string $suffix = ''): string
    {
        $path = tempnam(sys_get_temp_dir(), 'bulk_');
        $path = $path === false ? sys_get_temp_dir().'/bulk_'.uniqid() : $path;

        return $suffix === '' ? $path : $path.$suffix;
    }
}
