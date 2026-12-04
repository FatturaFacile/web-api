<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\MasterDataManagement\Application\Services\PartnerSummary;

/**
 * Merge of duplicate partners (POST) or its preview (GET, `partner_ids` in the query string).
 */
final class MergePartnersRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        if ($this->isMethod('GET')) {
            return ['partner_ids' => ['required', 'array', 'min:2', 'max:6'], 'partner_ids.*' => ['uuid', 'distinct']];
        }

        return [
            'survivor_partner_id' => ['required', 'uuid'],
            'absorbed_partner_ids' => ['required', 'array', 'min:1', 'max:5'],
            'absorbed_partner_ids.*' => ['uuid', 'distinct', 'different:survivor_partner_id'],
            'field_resolutions' => ['sometimes', 'array'],
            'field_resolutions.*' => ['uuid'],
        ];
    }

    public function after(): array
    {
        return [
            function ($validator): void {
                foreach (array_keys((array) $this->input('field_resolutions', [])) as $field) {
                    if (! in_array($field, PartnerSummary::MERGEABLE_FIELDS, true)) {
                        $validator->errors()->add('field_resolutions.'.$field, __('mdm.errors.merge_field_not_mergeable', ['field' => $field]));
                    }
                }
            },
        ];
    }
}
