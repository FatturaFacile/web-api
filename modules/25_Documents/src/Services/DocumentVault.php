<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Documents\Exceptions\StorageQuotaExceededException;
use Modules\Documents\Models\DmsBlob;
use Modules\Documents\Vault\EncryptingFilesystemAdapter;

/**
 * The tenant vault: stores files encrypted and deduplicated. A file whose SHA-256 is already in the vault is not written
 * again, the blob only gains a reference; a reference is dropped when a version goes away and the physical file is
 * deleted when the last one is gone, so removing one dossier link or version never breaks another that shares the bytes.
 */
final readonly class DocumentVault
{
    /**
     * Inject the collaborators.
     */
    public function __construct(private TenantContext $tenantContext, private StorageQuota $quota) {}

    /**
     * Name of the disk new files are written to.
     */
    public function diskName(): string
    {
        return (string) config('dms.vault.disk', 'dms_vault');
    }

    /**
     * Stores an upload (or finds the identical blob) and takes one reference on it.
     *
     * @throws StorageQuotaExceededException when a new blob does not fit in the quota
     */
    public function put(UploadedFile $file, string $sha256): DmsBlob
    {
        $existing = $this->retainExisting($sha256);

        if ($existing !== null) {
            return $existing;
        }

        $size = (int) $file->getSize();
        $encrypted = (bool) config('dms.vault.encrypt', true);
        $storedSize = $size + ($encrypted ? EncryptingFilesystemAdapter::Overhead : 0);
        $this->quota->assertRoomFor($storedSize);

        $disk = $this->diskName();
        $directory = "tenants/{$this->tenantId()}/dms";
        $name = Str::uuid().'.'.($file->guessExtension() ?: 'bin');
        $path = (string) $file->storeAs($directory, $name, $disk);

        try {
            return DB::transaction(function () use ($sha256, $disk, $path, $size, $storedSize, $encrypted): DmsBlob {
                $raced = $this->retainExisting($sha256);

                if ($raced !== null) {
                    Storage::disk($disk)->delete($path);

                    return $raced;
                }

                return DmsBlob::create([
                    'tenant_id' => $this->tenantId(),
                    'sha256' => $sha256,
                    'disk' => $disk,
                    'path' => $path,
                    'size' => $size,
                    'stored_size' => $storedSize,
                    'is_encrypted' => $encrypted,
                    'ref_count' => 1,
                ]);
            });
        } catch (\Throwable $exception) {
            Storage::disk($disk)->delete($path);

            throw $exception;
        }
    }

    /**
     * Takes one more reference on a blob (a restored version shares the bytes of the old one).
     */
    public function retain(DmsBlob $blob): DmsBlob
    {
        DmsBlob::query()->whereKey($blob->id)->increment('ref_count');

        return $blob->refresh();
    }

    /**
     * Drops one reference; the physical file goes with the last one. A file that was never in the vault (a version from
     * before the vault, `$blobId` null) is deleted outright, because only its version owned it.
     */
    public function release(?string $blobId, string $disk, string $path): void
    {
        if ($blobId === null) {
            Storage::disk($disk)->delete($path);

            return;
        }

        $remaining = DB::transaction(function () use ($blobId): ?DmsBlob {
            $blob = DmsBlob::query()->lockForUpdate()->find($blobId);

            if ($blob === null) {
                return null;
            }

            $blob->update(['ref_count' => max(0, $blob->ref_count - 1)]);

            if ($blob->ref_count > 0) {
                return $blob;
            }

            $blob->forceDelete();

            return null;
        });

        if ($remaining === null) {
            Storage::disk($disk)->delete($path);
        }
    }

    private function retainExisting(string $sha256): ?DmsBlob
    {
        return DB::transaction(function () use ($sha256): ?DmsBlob {
            $blob = DmsBlob::query()->lockForUpdate()->where('tenant_id', $this->tenantId())->where('sha256', $sha256)->first();

            if ($blob === null || ! Storage::disk($blob->disk)->exists($blob->path)) {
                if ($blob !== null) {
                    $blob->forceDelete();
                }

                return null;
            }

            $blob->update(['ref_count' => $blob->ref_count + 1]);

            return $blob;
        });
    }

    private function tenantId(): string
    {
        return (string) $this->tenantContext->getTenantId();
    }
}
