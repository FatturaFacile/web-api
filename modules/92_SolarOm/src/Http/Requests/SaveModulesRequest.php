<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Registers the modules of a string with their serial numbers and factory flash-test data.
 */
final class SaveModulesRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'modules' => ['required', 'array', 'min:1', 'max:200'],
            'modules.*.table_code' => ['required', 'string', 'max:30'],
            'modules.*.row_index' => ['sometimes', 'integer', 'min:0'],
            'modules.*.col_index' => ['sometimes', 'integer', 'min:0'],
            'modules.*.module_position_number' => ['required', 'integer', 'min:1'],
            'modules.*.serial_number' => ['required', 'string', 'max:80', 'distinct', Rule::unique('solar_module_serial_flashtests', 'serial_number')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')],
            'modules.*.manufacturer' => ['nullable', 'string', 'max:120'],
            'modules.*.model' => ['nullable', 'string', 'max:120'],
            'modules.*.flash_test_pmax_wp' => ['nullable', 'numeric', 'min:0'],
            'modules.*.flash_test_voc' => ['nullable', 'numeric', 'min:0'],
            'modules.*.flash_test_isc' => ['nullable', 'numeric', 'min:0'],
            'modules.*.flash_test_vmpp' => ['nullable', 'numeric', 'min:0'],
            'modules.*.flash_test_impp' => ['nullable', 'numeric', 'min:0'],
            'modules.*.temperature_coeff_pmax' => ['nullable', 'numeric', 'between:-2,0'],
            'modules.*.installation_date' => ['nullable', 'date'],
            'modules.*.warranty_years' => ['nullable', 'integer', 'between:1,40'],
        ];
    }
}
