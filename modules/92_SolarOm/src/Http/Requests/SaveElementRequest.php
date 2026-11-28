<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\ElementKind;
use Modules\SolarOm\Domain\Enums\ElementStatus;

/**
 * An inverter, MPPT tracker or PV string of a plant (the plant comes from the route).
 */
final class SaveElementRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $code = Rule::unique('solar_inverters_and_strings', 'code')->where('plant_id', (string) $this->route('id'))->whereNull('deleted_at');

        return [
            'element_kind' => ['required', Rule::enum(ElementKind::class)],
            'node_id' => ['nullable', 'uuid', $this->existsInTenant('solar_plant_subfields_and_substations')],
            'parent_id' => ['nullable', 'uuid', $this->existsInTenant('solar_inverters_and_strings')],
            'code' => ['required', 'string', 'max:40', $code],
            'name' => ['nullable', 'string', 'max:200'],
            'manufacturer' => ['nullable', 'string', 'max:120'],
            'model' => ['nullable', 'string', 'max:120'],
            'rated_power_kw' => ['nullable', 'numeric', 'min:0'],
            'tracker_group' => ['nullable', 'string', 'max:40'],
            'modules_count' => ['sometimes', 'integer', 'min:0', 'max:1000'],
            'string_kwp' => ['nullable', 'numeric', 'min:0'],
            'expected_isc_a' => ['nullable', 'numeric', 'min:0'],
            'expected_impp_a' => ['nullable', 'numeric', 'min:0'],
            'status' => ['sometimes', Rule::enum(ElementStatus::class)],
        ];
    }
}
