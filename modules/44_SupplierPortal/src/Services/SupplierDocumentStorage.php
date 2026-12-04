<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\SupplierPortalAttachment;
use Symfony\Component\HttpFoundation\StreamedResponse;
use Symfony\Component\HttpKernel\Exception\NotFoundHttpException;

/**
 * Stores the files a supplier sends through the portal (invoice PDF or XML, delivery note) outside the public disk,
 * under the tenant and the supplier, with their SHA-256 hash, and streams them back to the owner or to the buyer.
 */
final class SupplierDocumentStorage
{
    public function store(Supplier $supplier, string $ownerType, string $ownerId, UploadedFile $file): SupplierPortalAttachment
    {
        $disk = (string) config('supplier_portal.documents_disk');
        $name = $this->sanitize($file->getClientOriginalName());
        $path = $file->storeAs("supplier-portal/{$supplier->tenant_id}/{$supplier->id}/{$ownerType}", Str::uuid7().'_'.$name, $disk);

        return SupplierPortalAttachment::query()->create([
            'tenant_id' => $supplier->tenant_id,
            'supplier_id' => $supplier->id,
            'owner_type' => $ownerType,
            'owner_id' => $ownerId,
            'file_name' => $name,
            'mime_type' => $file->getClientMimeType() ?: 'application/octet-stream',
            'size_bytes' => (int) $file->getSize(),
            'disk' => $disk,
            'path' => (string) $path,
            'sha256' => hash_file('sha256', $file->getRealPath()) ?: '',
        ]);
    }

    public function stream(SupplierPortalAttachment $attachment): StreamedResponse
    {
        if (! Storage::disk($attachment->disk)->exists($attachment->path)) {
            throw new NotFoundHttpException('The file is no longer available.');
        }

        return Storage::disk($attachment->disk)->download($attachment->path, $attachment->file_name, [
            'Content-Type' => $attachment->mime_type,
            'X-Content-Type-Options' => 'nosniff',
        ]);
    }

    private function sanitize(string $name): string
    {
        $cleaned = preg_replace('/[^A-Za-z0-9._-]/', '_', basename(str_replace('\\', '/', $name)));

        return $cleaned !== null && $cleaned !== '' ? mb_substr($cleaned, 0, 200) : 'file.bin';
    }
}
