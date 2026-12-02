<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Domain\Enums\AssetStatus;
use Modules\SoftwareMspOperations\Domain\Enums\AssetType;
use Modules\SoftwareMspOperations\Domain\Enums\Criticality;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Create or change a configuration item of the customer CMDB.
 */
final class SaveAssetRequest extends FormRequest
{
    use MspRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->required();

        return [
            'customer_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'asset_tag' => ['nullable', 'string', 'max:60', Rule::unique('customer_it_assets', 'asset_tag')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:200'],
            'asset_type' => [$required, Rule::enum(AssetType::class)],
            'status' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::enum(AssetStatus::class)],
            'criticality' => ['nullable', Rule::enum(Criticality::class)],
            'manufacturer' => ['nullable', 'string', 'max:120'],
            'model' => ['nullable', 'string', 'max:120'],
            'serial_number' => ['nullable', 'string', 'max:120'],
            'hostname' => ['nullable', 'string', 'max:160'],
            'ip_address' => ['nullable', 'string', 'max:64'],
            'location' => ['nullable', 'string', 'max:200'],
            'purchased_on' => ['nullable', 'date'],
            'warranty_expires_on' => ['nullable', 'date'],
            'maintenance_expires_on' => ['nullable', 'date'],
            'custom_attributes' => ['nullable', 'array', 'max:50'],
            'custom_attributes.*' => ['nullable', Rule::anyOf([['string', 'max:1000'], ['numeric'], ['boolean']])],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
