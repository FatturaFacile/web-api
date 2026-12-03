<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Unique;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\CriticalityClass;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;

/**
 * Create or update an asset of the hierarchy. The asset code and the QR tag are unique inside the company.
 */
final class SaveAssetRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();
        $unique = static fn (string $column, mixed $ignore): Unique => Rule::unique('ieam_plant_assets', $column)->where('tenant_id', $tenantId)->ignore($ignore);
        $self = $this->route('id');

        return [
            'parent_asset_id' => ['nullable', 'uuid'],
            'hierarchy_level' => ['sometimes', Rule::in(HierarchyLevel::values())],
            'work_center_id' => ['nullable', 'uuid'],
            'fixed_asset_id' => ['nullable', 'uuid'],
            'asset_code' => [$required, 'string', 'max:60', $unique('asset_code', $self)],
            'asset_tag_qr' => ['nullable', 'string', 'max:120', $unique('asset_tag_qr', $self)],
            'name' => [$required, 'string', 'max:200'],
            'manufacturer' => ['nullable', 'string', 'max:160'],
            'model' => ['nullable', 'string', 'max:160'],
            'serial_number' => ['nullable', 'string', 'max:120'],
            'commissioning_date' => ['nullable', 'date_format:Y-m-d'],
            'status' => ['sometimes', Rule::in(AssetStatus::values())],
            'criticality_class' => ['sometimes', Rule::in(CriticalityClass::values())],
            'jurisdiction' => ['sometimes', Rule::in(Jurisdiction::values())],
            'equipment_class' => ['nullable', 'string', 'max:40'],
            'replacement_value' => ['nullable', 'numeric', 'min:0', 'max:9999999999999'],
            'running_hours_counter' => ['nullable', 'numeric', 'min:0'],
            'cycles_stroke_counter' => ['nullable', 'integer', 'min:0'],
            'tax_credit_program' => ['sometimes', Rule::in(TaxCreditProgram::values())],
            'sworn_appraisal_reference' => ['nullable', 'string', 'max:120'],
            'sworn_appraisal_date' => ['nullable', 'date_format:Y-m-d'],
            'responsible_user_id' => ['nullable', 'uuid'],
        ];
    }
}
