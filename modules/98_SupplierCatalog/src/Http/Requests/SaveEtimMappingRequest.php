<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Create or change the mapping of an ETIM class to an internal product category.
 */
final class SaveEtimMappingRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Class codes are compared and stored in capitals.
     */
    protected function prepareForValidation(): void
    {
        if (is_string($this->input('etim_class_code'))) {
            $this->merge(['etim_class_code' => mb_strtoupper(trim($this->input('etim_class_code')))]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();
        $current = $this->route('id');

        return [
            'etim_class_code' => [$required, 'string', 'max:20', Rule::unique('supplier_etim_category_mappings', 'etim_class_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($current)],
            'etim_version' => ['nullable', 'string', 'max:10'],
            'product_category_id' => [$required, 'uuid', Rule::exists('product_categories', 'id')->where('tenant_id', $tenantId)],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
