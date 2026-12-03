<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Application\Services\CustomFieldQueryFilter;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * Export of the records of an entity (the entity is in the route) with the columns the grid shows and the custom field filters and sort of the grid.
 */
final class ExportRecordsRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'format' => ['sometimes', Rule::in(['csv', 'xlsx'])],
            'columns' => ['sometimes', 'array', 'max:100'],
            'columns.*' => ['string', 'regex:/^(cf\.)?[a-z][a-z0-9_]{0,62}$/'],
            'ids' => ['sometimes', 'array', 'max:5000'],
            'ids.*' => ['uuid'],
            'cf_filter' => ['sometimes', 'array', 'max:20'],
            'cf_filter.*' => ['nullable'],
            'cf_sort' => ['sometimes', 'nullable', 'string', 'regex:/^-?[a-z][a-z0-9_]{0,62}$/'],
        ];
    }

    /**
     * Filter operators outside the closed list are ignored by the query filter; here they are rejected so the caller learns about the typo.
     */
    public function after(): array
    {
        return [function ($validator): void {
            foreach ((array) $this->input('cf_filter', []) as $condition) {
                if (is_array($condition) && array_diff(array_keys($condition), CustomFieldQueryFilter::OPERATORS) !== []) {
                    $validator->errors()->add('cf_filter', app(CustomFieldsDictionary::class)->error('filter_operator'));
                }
            }
        }];
    }
}
