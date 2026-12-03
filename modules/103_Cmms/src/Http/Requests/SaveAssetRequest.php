<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\AssetLevel;
use Modules\Cmms\Domain\Enums\Criticality;
use Modules\Cmms\Domain\Enums\MeterType;
use Modules\Cmms\Domain\Enums\OperationalStatus;

/** Create or change an asset of the registry. */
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
        $tenantId = app(TenantContext::class)->getTenantId();
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $id = $this->route('id');

        return [
            'parent_id' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
            'asset_level' => [$required, Rule::in(AssetLevel::values())],
            'code' => [$required, 'string', 'max:60', Rule::unique('cmms_assets', 'code')->where('tenant_id', $tenantId)->ignore($id)],
            'name' => [$required, 'string', 'max:200'],
            'description' => ['nullable', 'string', 'max:5000'],
            'serial_number' => ['nullable', 'string', 'max:120'],
            'manufacturer' => ['nullable', 'string', 'max:160'],
            'model' => ['nullable', 'string', 'max:160'],
            'manufacture_year' => ['nullable', 'integer', 'min:1800', 'max:2200'],
            'installation_date' => ['nullable', 'date'],
            'warranty_expires_at' => ['nullable', 'date'],
            'criticality' => ['sometimes', Rule::in(Criticality::values())],
            'operational_status' => ['sometimes', Rule::in(OperationalStatus::values())],
            'location' => ['nullable', 'string', 'max:200'],
            'department' => ['nullable', 'string', 'max:160'],
            'specs' => ['nullable', 'array', 'max:100'],
            'barcode' => ['nullable', 'string', 'max:120', Rule::unique('cmms_assets', 'barcode')->where('tenant_id', $tenantId)->ignore($id)],
            'meter_type' => ['nullable', Rule::in(MeterType::values())],
            'meter_unit' => ['nullable', 'string', 'max:30'],
            'operating_hours_per_day' => ['sometimes', 'numeric', 'min:0', 'max:24'],
        ];
    }
}
