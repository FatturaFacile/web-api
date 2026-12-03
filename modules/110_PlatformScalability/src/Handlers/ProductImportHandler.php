<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Handlers;

use App\Models\Product;
use Illuminate\Validation\Rule;

/**
 * Bulk import of products. Columns: sku, name, barcode, description, unit_measure, cost_price, sale_price, tax_rate. A SKU that exists in the tenant, or that
 * repeats inside the file, is rejected (the import is safe to re-run).
 */
final class ProductImportHandler extends CsvImportHandler
{
    public function type(): string
    {
        return 'import.products';
    }

    protected function rules(string $tenantId): array
    {
        return [
            'sku' => ['required', 'string', 'max:100', Rule::unique('products', 'sku')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'name' => ['required', 'string', 'max:255'],
            'barcode' => ['nullable', 'string', 'max:64'],
            'description' => ['nullable', 'string'],
            'unit_measure' => ['nullable', 'string', 'max:20'],
            'cost_price' => ['nullable', 'numeric', 'min:0'],
            'sale_price' => ['nullable', 'numeric', 'min:0'],
            'tax_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }

    protected function uniqueKey(array $row): ?string
    {
        return isset($row['sku']) ? mb_strtoupper((string) $row['sku']) : null;
    }

    protected function persist(array $row, string $tenantId): void
    {
        Product::query()->create(['tenant_id' => $tenantId, ...$row] + ['unit_measure' => 'PZ']);
    }
}
