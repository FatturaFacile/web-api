<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Enums\PassportAuthority;
use Modules\EquineVertical\Domain\Enums\Sex;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Create or change an equine dossier. The food chain status is only accepted on creation: afterwards it changes through its own (irreversible) action.
 */
final class SaveDossierRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $point = ['required', 'numeric', 'between:0,100'];

        return [
            'name' => [$required, 'string', 'max:120'],
            'sex' => ['sometimes', Rule::enum(Sex::class)],
            'birth_date' => ['nullable', 'date'],
            'breed' => ['nullable', 'string', 'max:80'],
            'coat_color' => ['nullable', 'string', 'max:60'],
            'jurisdiction' => ['sometimes', Rule::in((array) config('equine_vertical.jurisdictions'))],
            'owner_customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'ueln_code' => ['nullable', 'string', 'size:15', 'regex:'.config('equine_vertical.identifiers.ueln_pattern')],
            'microchip_code' => ['nullable', 'string', 'size:15', 'regex:'.config('equine_vertical.identifiers.microchip_pattern')],
            'passport_number' => ['nullable', 'string', 'max:40'],
            'passport_authority' => ['nullable', Rule::enum(PassportAuthority::class)],
            'food_chain_status' => [$this->isMethod('POST') ? 'sometimes' : 'prohibited', Rule::enum(FoodChainStatus::class)],
            'last_fei_flu_vaccination_date' => ['nullable', 'date'],
            'next_fei_flu_due_date' => ['nullable', 'date'],
            'last_ehv_vaccination_date' => ['nullable', 'date'],
            'next_ehv_due_date' => ['nullable', 'date'],
            'last_coggins_test_date' => ['nullable', 'date'],
            'next_coggins_due_date' => ['nullable', 'date'],
            'next_deworming_due_date' => ['nullable', 'date'],
            'next_dentistry_due_date' => ['nullable', 'date'],
            'next_farrier_due_date' => ['nullable', 'date'],
            'stall_box_id' => ['nullable', 'uuid', $this->inTenant('equine_stable_boxes')],
            'paddock_id' => ['nullable', 'uuid', $this->inTenant('equine_stable_boxes')],
            'notes' => ['nullable', 'string', 'max:5000'],
            'fei_silhouette_markings' => ['nullable', 'array'],
            'fei_silhouette_markings.coat_color' => ['nullable', 'string', 'max:60'],
            'fei_silhouette_markings.whorls' => ['nullable', 'array', 'max:50'],
            'fei_silhouette_markings.whorls.*.x' => $point,
            'fei_silhouette_markings.whorls.*.y' => $point,
            'fei_silhouette_markings.whorls.*.note' => ['nullable', 'string', 'max:200'],
            'fei_silhouette_markings.socks' => ['nullable', 'array', 'max:50'],
            'fei_silhouette_markings.socks.*.limb' => ['required', 'in:LF,RF,LH,RH'],
            'fei_silhouette_markings.socks.*.x' => $point,
            'fei_silhouette_markings.socks.*.y' => $point,
            'fei_silhouette_markings.socks.*.note' => ['nullable', 'string', 'max:200'],
            'fei_silhouette_markings.scars' => ['nullable', 'array', 'max:50'],
            'fei_silhouette_markings.scars.*.x' => $point,
            'fei_silhouette_markings.scars.*.y' => $point,
            'fei_silhouette_markings.scars.*.note' => ['nullable', 'string', 'max:200'],
            'fei_silhouette_markings.lameness' => ['nullable', 'array'],
            'fei_silhouette_markings.lameness.LF' => ['nullable', 'integer', 'between:0,5'],
            'fei_silhouette_markings.lameness.RF' => ['nullable', 'integer', 'between:0,5'],
            'fei_silhouette_markings.lameness.LH' => ['nullable', 'integer', 'between:0,5'],
            'fei_silhouette_markings.lameness.RH' => ['nullable', 'integer', 'between:0,5'],
            'feeding_plan' => ['nullable', 'array'],
            'feeding_plan.hay_kg' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'feeding_plan.oats_kg' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'feeding_plan.electrolytes' => ['nullable', 'string', 'max:200'],
            'feeding_plan.supplements' => ['nullable', 'array', 'max:30'],
            'feeding_plan.supplements.*.name' => ['required', 'string', 'max:80'],
            'feeding_plan.supplements.*.quantity' => ['nullable', 'numeric', 'min:0'],
            'feeding_plan.supplements.*.unit' => ['nullable', 'string', 'max:20'],
            'feeding_plan.schedule' => ['nullable', 'array'],
            'feeding_plan.schedule.morning' => ['nullable', 'array', 'max:20'],
            'feeding_plan.schedule.noon' => ['nullable', 'array', 'max:20'],
            'feeding_plan.schedule.evening' => ['nullable', 'array', 'max:20'],
            'feeding_plan.schedule.*.*.feed' => ['required', 'string', 'max:80'],
            'feeding_plan.schedule.*.*.quantity' => ['nullable', 'string', 'max:40'],
        ];
    }
}
