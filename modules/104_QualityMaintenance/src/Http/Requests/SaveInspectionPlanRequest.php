<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Validation\Rule;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\InspectionPlanItem;

/**
 * Creates an inspection plan, changes a draft one or gives the changes of a new revision (everything optional then). Quantitative characteristics need at
 * least one tolerance limit and lsl <= nominal <= usl.
 */
final class SaveInspectionPlanRequest extends QmcRequest
{
    protected function prepareForValidation(): void
    {
        if (is_string($this->input('code'))) {
            $this->merge(['code' => strtoupper(trim($this->input('code')))]);
        }
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->requiredWhenCreating();

        return [
            'code' => $this->isCreating()
                ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-\/]+$/', Rule::unique('qmc_inspection_plans', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]
                : ['sometimes', 'nullable', 'string'],
            'name' => [$required, 'string', 'max:200'],
            'scope' => [$required, Rule::in(InspectionPlan::Scopes)],
            'item_id' => ['sometimes', 'nullable', 'uuid', $this->ownRecord('products')],
            'item_category' => ['sometimes', 'nullable', 'string', 'max:120'],
            'production_order_id' => ['sometimes', 'nullable', 'uuid'],
            'production_order_reference' => ['sometimes', 'nullable', 'string', 'max:80'],
            'standards' => ['sometimes', 'nullable', 'array'],
            'standards.iso_9001' => ['sometimes', 'boolean'],
            'standards.iatf_16949' => ['sometimes', 'boolean'],
            'standards.gmp' => ['sometimes', 'boolean'],
            'sampling_method' => ['sometimes', Rule::in(InspectionPlan::SamplingMethods)],
            'aql_level' => ['nullable', 'string', 'max:20', 'required_if:sampling_method,aql'],
            'sample_size' => ['nullable', 'integer', 'min:1', 'max:1000000', 'required_if:sampling_method,fixed'],
            'description' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'is_active' => ['sometimes', 'boolean'],
            'items' => $this->isCreating() ? ['required', 'array', 'min:1', 'max:200'] : ['sometimes', 'array', 'min:1', 'max:200'],
            'items.*.characteristic_code' => ['required', 'string', 'max:60', 'distinct'],
            'items.*.name' => ['required', 'string', 'max:200'],
            'items.*.inspection_type' => ['required', Rule::in(InspectionPlanItem::Types)],
            'items.*.unit' => ['nullable', 'string', 'max:20'],
            'items.*.nominal' => ['nullable', 'numeric'],
            'items.*.lsl' => ['nullable', 'numeric'],
            'items.*.usl' => ['nullable', 'numeric'],
            'items.*.warning_margin_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'items.*.severity' => ['nullable', Rule::in(InspectionPlanItem::Severities)],
            'items.*.instrument_type' => ['nullable', 'string', 'max:80'],
            'items.*.is_mandatory' => ['nullable', 'boolean'],
            'items.*.sort_order' => ['nullable', 'integer', 'min:0'],
            'items.*.max_defects' => ['nullable', 'integer', 'min:0'],
            'items.*.notes' => ['nullable', 'string', 'max:2000'],
        ];
    }

    public function withValidator(Validator $validator): void
    {
        $validator->after(function (Validator $validator): void {
            foreach ((array) $this->input('items', []) as $index => $item) {
                if (($item['inspection_type'] ?? null) !== 'quantitative') {
                    continue;
                }

                $lsl = $item['lsl'] ?? null;
                $usl = $item['usl'] ?? null;
                $nominal = $item['nominal'] ?? null;

                if ($lsl === null && $usl === null) {
                    $validator->errors()->add("items.{$index}.lsl", $this->text('tolerance_limit_required'));

                    continue;
                }

                $ordered = array_values(array_filter([$lsl, $nominal, $usl], static fn (mixed $value): bool => $value !== null && $value !== ''));

                foreach ($ordered as $position => $value) {
                    if ($position > 0 && (float) $ordered[$position - 1] > (float) $value) {
                        $validator->errors()->add("items.{$index}.nominal", $this->text('tolerance_order'));

                        break;
                    }
                }
            }
        });
    }
}
