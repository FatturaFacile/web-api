<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Modules\QualityInspection\Domain\Enums\FishboneCategory;

/**
 * Opens an 8D investigation (POST: title and NCRs) or changes the content of its disciplines (PUT).
 */
final class SaveEightDRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');

        $rules = [
            'title' => [$create ? 'required' : 'sometimes', 'string', 'max:190'],
            'lead_owner_id' => ['nullable', 'uuid', $this->member()],
            'team_member_ids' => ['sometimes', 'array', 'max:30'],
            'team_member_ids.*' => ['uuid', $this->member()],
            'problem_description' => ['sometimes', 'array'],
            'problem_description.who' => ['nullable', 'string', 'max:1000'],
            'problem_description.what' => ['nullable', 'string', 'max:1000'],
            'problem_description.where' => ['nullable', 'string', 'max:1000'],
            'problem_description.when' => ['nullable', 'string', 'max:1000'],
            'problem_description.why' => ['nullable', 'string', 'max:1000'],
            'problem_description.how' => ['nullable', 'string', 'max:1000'],
            'problem_description.how_many' => ['nullable', 'string', 'max:1000'],
            'five_whys' => ['sometimes', 'array', 'max:7'],
            'five_whys.*.why' => ['nullable', 'string', 'max:500'],
            'five_whys.*.answer' => ['nullable', 'string', 'max:1000'],
            'ishikawa' => ['sometimes', 'array'],
            'root_cause_summary' => ['nullable', 'string', 'max:4000'],
            'implementation_notes' => ['nullable', 'string', 'max:4000'],
            'validation_notes' => ['nullable', 'string', 'max:4000'],
            'systemic_notes' => ['nullable', 'string', 'max:4000'],
            'effectiveness_check_date' => ['nullable', 'date'],
        ];

        foreach (FishboneCategory::values() as $category) {
            $rules['ishikawa.'.$category] = ['sometimes', 'array', 'max:20'];
            $rules['ishikawa.'.$category.'.*'] = ['nullable', 'string', 'max:300'];
        }

        if ($create) {
            $rules['ncr_ids'] = ['required', 'array', 'min:1', 'max:50'];
            $rules['ncr_ids.*'] = ['uuid', $this->ownRow('qi_ncrs')];
        }

        return $rules;
    }
}
