<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Upload of a METEL discount family file for one supplier.
 */
final class ImportDiscountFileRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        $value = $this->input('options');

        if (is_string($value) && $value !== '') {
            $decoded = json_decode($value, true);
            $this->merge(['options' => is_array($decoded) ? $decoded : null]);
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
            'options' => ['nullable', 'array'],
            'options.charset' => ['nullable', 'string', 'max:20'],
            'options.layout' => ['nullable', 'array', 'max:40'],
            'options.layout.*' => ['array', 'size:2'],
        ];
    }
}
