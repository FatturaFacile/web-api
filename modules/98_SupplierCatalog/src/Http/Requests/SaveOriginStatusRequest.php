<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierCatalog\Domain\Enums\PreferentialStatus;

/**
 * Create or change the origin and duty data of a supplier, or of one article of the supplier.
 */
final class SaveOriginStatusRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');
        $required = $create ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'supplier_id' => [$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'item_id' => [$create ? 'nullable' : 'prohibited', 'uuid', Rule::exists('external_catalog_items', 'id')->where('tenant_id', $tenantId)],
            'origin_country' => [$required, 'string', 'size:2', 'alpha'],
            'preferential_status' => [$required, Rule::enum(PreferentialStatus::class)],
            'agreement_code' => ['nullable', 'string', 'max:60'],
            'hs_code' => ['nullable', 'string', 'max:12', 'regex:/^[0-9. ]+$/'],
            'duty_rate_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'preferential_duty_rate_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'valid_from' => ['nullable', 'date'],
            'valid_until' => ['nullable', 'date', 'after_or_equal:valid_from'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }

    /**
     * The country code is stored in capitals.
     */
    protected function prepareForValidation(): void
    {
        if (is_string($this->input('origin_country'))) {
            $this->merge(['origin_country' => strtoupper($this->input('origin_country'))]);
        }
    }
}
