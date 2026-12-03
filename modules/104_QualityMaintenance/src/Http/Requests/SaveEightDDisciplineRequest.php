<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Data of one discipline of an 8D report; the rules depend on the discipline number of the route.
 */
final class SaveEightDDisciplineRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return match ((int) $this->route('n')) {
            1 => [
                'leader_id' => ['required', 'uuid', Rule::exists('users', 'id')],
                'members' => ['sometimes', 'array', 'max:30'],
                'members.*.user_id' => ['required', 'uuid', Rule::exists('users', 'id')],
                'members.*.role' => ['nullable', 'string', 'max:80'],
            ],
            2 => [
                'who' => ['sometimes', 'nullable', 'string', 'max:2000'],
                'what' => ['sometimes', 'nullable', 'string', 'max:2000'],
                'where' => ['sometimes', 'nullable', 'string', 'max:2000'],
                'when' => ['sometimes', 'nullable', 'string', 'max:200'],
                'why' => ['sometimes', 'nullable', 'string', 'max:2000'],
                'how' => ['sometimes', 'nullable', 'string', 'max:2000'],
                'how_many' => ['sometimes', 'nullable', 'string', 'max:200'],
            ],
            3 => [
                'actions' => ['sometimes', 'array', 'max:50'],
                'actions.*.description' => ['required', 'string', 'max:2000'],
                'actions.*.responsible_id' => ['nullable', 'uuid', Rule::exists('users', 'id')],
                'actions.*.due_date' => ['nullable', 'date'],
                'actions.*.done' => ['nullable', 'boolean'],
                'effectiveness_verified' => ['sometimes', 'boolean'],
                'verified_at' => ['sometimes', 'nullable', 'date'],
            ],
            4 => [
                'why_chain' => ['sometimes', 'array', 'max:5'],
                'why_chain.*' => ['nullable', 'string', 'max:1000'],
                'ishikawa' => ['sometimes', 'array'],
                'ishikawa.man' => ['sometimes', 'array'],
                'ishikawa.machine' => ['sometimes', 'array'],
                'ishikawa.material' => ['sometimes', 'array'],
                'ishikawa.method' => ['sometimes', 'array'],
                'ishikawa.measurement' => ['sometimes', 'array'],
                'ishikawa.environment' => ['sometimes', 'array'],
                'ishikawa.*.*' => ['string', 'max:500'],
                'escape_point' => ['sometimes', 'nullable', 'string', 'max:2000'],
            ],
            5, 6 => [
                'notes' => ['sometimes', 'nullable', 'string', 'max:10000'],
            ],
            7 => [
                'items' => ['sometimes', 'array', 'max:50'],
                'items.*.type' => ['required', Rule::in(['fmea', 'control_plan', 'sop', 'training', 'other'])],
                'items.*.description' => ['required', 'string', 'max:2000'],
                'items.*.done' => ['nullable', 'boolean'],
            ],
            8 => [
                'recognition_notes' => ['sometimes', 'nullable', 'string', 'max:10000'],
            ],
            default => ['n' => ['prohibited']],
        };
    }
}
