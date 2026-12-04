<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Enums\ImportStatus;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Jobs\ProcessCatalogImportJob;
use Modules\SupplierCatalog\Models\CatalogImport;

/**
 * Accepts the upload of a price list: stores the file on the private disk, records the import and queues the streaming job.
 */
final class ImportService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array{supplier_id: string, format?: string|null, currency?: string|null, diff_threshold?: int|float|string|null, mapping?: array<string, mixed>|null, options?: array<string, mixed>|null}  $data
     */
    public function store(UploadedFile $file, array $data, ?string $userId): CatalogImport
    {
        $tenantId = (string) $this->tenantContext->getTenantId();
        $supplier = Supplier::query()->whereKey($data['supplier_id'])->first();

        if ($supplier === null) {
            throw SupplierCatalogException::because('supplier_not_found');
        }

        $format = ImportFormat::tryFrom((string) ($data['format'] ?? 'auto')) ?? ImportFormat::AUTO;
        $disk = (string) config('supplier_catalog.disk');
        $name = $this->safeName($file->getClientOriginalName());
        $path = Storage::disk($disk)->putFileAs('supplier-catalogs/'.$tenantId.'/'.Str::uuid7(), $file, $name);

        if (! is_string($path)) {
            throw SupplierCatalogException::because('file_unreadable');
        }

        $import = CatalogImport::create([
            'tenant_id' => $tenantId,
            'supplier_id' => $supplier->id,
            'format' => $format,
            'status' => ImportStatus::PENDING,
            'file_name' => $name,
            'file_path' => $path,
            'file_size' => (int) $file->getSize(),
            'currency' => strtoupper((string) ($data['currency'] ?? '')) ?: $this->defaultCurrency($format, (string) $supplier->currency),
            'diff_threshold' => (float) ($data['diff_threshold'] ?? config('supplier_catalog.default_diff_threshold', 5.0)),
            'mapping' => $data['mapping'] ?? null,
            'options' => $data['options'] ?? null,
            'created_by' => $userId,
        ]);

        ProcessCatalogImportJob::dispatch((string) $import->id, $tenantId);

        return $import;
    }

    public function delete(CatalogImport $import): void
    {
        if (! $import->status->isFinal()) {
            throw SupplierCatalogException::because('import_in_progress', [], 409);
        }

        Storage::disk((string) config('supplier_catalog.disk'))->delete($import->file_path);
        $import->delete();
    }

    private function defaultCurrency(ImportFormat $format, string $supplierCurrency): string
    {
        if ($format === ImportFormat::ELDAS) {
            return 'CHF';
        }

        return strlen($supplierCurrency) === 3 ? strtoupper($supplierCurrency) : 'EUR';
    }

    private function safeName(string $original): string
    {
        $name = preg_replace('/[^A-Za-z0-9._-]+/', '_', basename($original)) ?? 'catalog';

        return $name === '' || $name === '.' ? 'catalog' : mb_substr($name, -120);
    }
}
