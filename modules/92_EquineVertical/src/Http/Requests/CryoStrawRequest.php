<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\CryoAction;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Operation on the cryo tank inventory: add a batch of straws, adjust, reserve, release or consume.
 */
final class CryoStrawRequest extends FormRequest
{
    use EquineRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $add = $this->input('action') === CryoAction::ADD->value;

        return [
            'action' => ['required', Rule::enum(CryoAction::class)],
            'quantity' => ['required', 'integer', 'min:0', 'max:100000'],
            'straw_id' => [$add ? 'nullable' : 'required', 'uuid', $this->inTenant('equine_cryo_straws')],
            'tank_code' => [$add ? 'required' : 'nullable', 'string', 'max:40'],
            'canister_number' => [$add ? 'required' : 'nullable', 'string', 'max:20'],
            'goblet_color_code' => [$add ? 'required' : 'nullable', 'string', 'max:20'],
            'stallion_name' => [$add ? 'required' : 'nullable', 'string', 'max:120'],
            'stallion_ueln' => ['nullable', 'string', 'size:15', 'regex:'.config('equine_vertical.identifiers.ueln_pattern')],
            'batch_code' => [$add ? 'required' : 'nullable', 'string', 'max:60'],
        ];
    }
}
