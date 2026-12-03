<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\Criticality;

/**
 * A required supplier document type, on creation (POST) or change (PUT).
 */
final class DocumentRequirementRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * With alert steps and no alert_days, the first (farthest) step is the alert window of the requirement.
     */
    protected function prepareForValidation(): void
    {
        $steps = $this->input('alert_thresholds');

        if (is_array($steps) && $steps !== [] && ! $this->has('alert_days')) {
            $numeric = array_filter($steps, 'is_numeric');
            $this->merge(['alert_days' => $numeric === [] ? null : (int) max($numeric)]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $presence = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'code' => [$presence, 'string', 'max:40', 'regex:/^[A-Z0-9_]+$/', Rule::unique('sp_document_requirements', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))->whereNull('deleted_at')],
            'name' => [$presence, 'string', 'max:150'],
            'country' => ['nullable', 'string', 'size:2', 'in:IT,CH'],
            'is_mandatory' => ['sometimes', 'boolean'],
            'requires_expiry' => ['sometimes', 'boolean'],
            'validity_days' => ['nullable', 'integer', 'min:1', 'max:3650'],
            'alert_days' => ['sometimes', 'integer', 'min:1', 'max:365'],
            'is_active' => ['sometimes', 'boolean'],
            'sort_order' => ['sometimes', 'integer', 'min:0', 'max:65000'],
            'criticality' => ['sometimes', Rule::in(Criticality::values())],
            'supplier_category_id' => ['nullable', 'uuid', Rule::exists('supplier_categories', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'legal_reference' => ['nullable', 'string', 'max:255'],
            'issuing_authority' => ['nullable', 'string', 'max:150'],
            'alert_thresholds' => ['nullable', 'array', 'max:8'],
            'alert_thresholds.*' => ['integer', 'min:1', 'max:365', 'distinct'],
            'name_key' => ['nullable', 'string', 'max:150', 'regex:/^[A-Z0-9_.]+$/'],
            'description_key' => ['nullable', 'string', 'max:150', 'regex:/^[A-Z0-9_.]+$/'],
        ];
    }
}
