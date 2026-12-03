<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;

/**
 * Stores the generated XML, PDF and structured JSON of a run on a tenant-isolated path of the configured disk:
 * self-billing/{tenant}/{supplier}/{run}/{number}.{ext}. Nothing is written inside a database transaction.
 */
final class SelfBillingArtifactStore
{
    public const array Mime = [
        'xml' => 'application/xml',
        'pdf' => 'application/pdf',
        'json' => 'application/json',
    ];

    public function disk(): string
    {
        return (string) (config('self_billing.disk') ?: config('supplier_portal.documents_disk', 'local'));
    }

    /**
     * Writes the artefact and returns its path and SHA-256.
     *
     * @return array{path: string, sha256: string}
     */
    public function put(SelfBillingRun $run, string $extension, string $content): array
    {
        $path = $this->directory($run).'/'.$this->baseName($run).'.'.$extension;
        Storage::disk($this->disk())->put($path, $content);

        return ['path' => $path, 'sha256' => hash('sha256', $content)];
    }

    /**
     * The content of a stored artefact, null when it does not exist.
     */
    public function get(SelfBillingRun $run, string $extension): ?string
    {
        $path = match ($extension) {
            'xml' => $run->xml_path,
            'pdf' => $run->pdf_path,
            'json' => $run->json_path,
            default => null,
        };

        if ($path === null || ! $this->ownsPath($run, $path)) {
            return null;
        }

        $disk = Storage::disk($run->storage_disk ?: $this->disk());

        return $disk->exists($path) ? $disk->get($path) : null;
    }

    public function fileName(SelfBillingRun $run, string $extension): string
    {
        return $this->baseName($run).'.'.$extension;
    }

    public function deleteAll(SelfBillingRun $run): void
    {
        Storage::disk($run->storage_disk ?: $this->disk())->deleteDirectory($this->directory($run));
    }

    /**
     * A stored path is read only when it lies inside the directory of its own run: a path never leaves the tenant.
     */
    private function ownsPath(SelfBillingRun $run, string $path): bool
    {
        return str_starts_with($path, $this->directory($run).'/') && ! str_contains($path, '..');
    }

    private function directory(SelfBillingRun $run): string
    {
        return "self-billing/{$run->tenant_id}/{$run->supplier_id}/{$run->id}";
    }

    private function baseName(SelfBillingRun $run): string
    {
        $number = (string) preg_replace('/[^A-Za-z0-9_-]+/', '-', (string) ($run->document_number ?: $run->id));

        return trim($number, '-') ?: (string) $run->id;
    }
}
