<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;

/**
 * Upload of a supplier price list (multipart): the file, its supplier and how to read it. `mapping` and `options` may arrive as JSON text.
 */
final class StoreImportRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        foreach (['mapping', 'options'] as $field) {
            $value = $this->input($field);

            if (is_string($value) && $value !== '') {
                $decoded = json_decode($value, true);
                $this->merge([$field => is_array($decoded) ? $decoded : null]);
            }
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'file' => ['required', 'file', 'max:'.((int) config('supplier_catalog.max_upload_mb', 1024) * 1024)],
            'supplier_id' => ['required', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'format' => ['nullable', Rule::enum(ImportFormat::class)],
            'currency' => ['nullable', 'string', 'size:3'],
            'diff_threshold' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'mapping' => ['nullable', 'array'],
            'mapping.columns' => ['nullable', 'array'],
            'options' => ['nullable', 'array'],
            'options.charset' => ['nullable', 'string', 'max:20'],
            'options.delimiter' => ['nullable', 'string', 'max:1'],
            'options.sheet' => ['nullable', 'integer', 'min:1', 'max:50'],
            'options.has_header' => ['nullable', 'boolean'],
            'options.price_decimals' => ['nullable', 'integer', 'min:0', 'max:6'],
            'options.net_indicator' => ['nullable', 'string', 'max:2'],
            'options.layout' => ['nullable', 'array', 'max:40'],
            'options.layout.*' => ['array', 'size:2'],
            'options.datanorm_columns' => ['nullable', 'array'],
        ];
    }
}
