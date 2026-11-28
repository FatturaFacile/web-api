<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\NodeType;

/**
 * A subfield or an MV/LV cabin of a plant (the plant comes from the route).
 */
final class SaveNodeRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $code = Rule::unique('solar_plant_subfields_and_substations', 'code')->where('plant_id', (string) $this->route('id'))->whereNull('deleted_at');

        return [
            'node_type' => ['required', Rule::enum(NodeType::class)],
            'parent_id' => ['nullable', 'uuid', $this->existsInTenant('solar_plant_subfields_and_substations')],
            'code' => ['required', 'string', 'max:40', $code],
            'name' => ['required', 'string', 'max:200'],
            'sort_order' => ['sometimes', 'integer', 'min:0'],
            'voltage_kv' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
