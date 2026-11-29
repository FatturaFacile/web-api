<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Assign a sample bag in consignment to an agent.
 */
final class AssignSampleBagRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'agent_name' => ['required', 'string', 'max:120'],
            'agent_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'campaign' => ['required', Rule::in((array) config('eyewear.campaigns'))],
            'campaign_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.variant_id' => ['required', 'uuid', $this->inTenant('eyewear_colorway_variants')],
            'items.*.tray_number' => ['nullable', 'integer', 'min:1', 'max:99'],
            'items.*.quantity' => ['nullable', 'integer', 'min:1', 'max:50'],
        ];
    }
}
