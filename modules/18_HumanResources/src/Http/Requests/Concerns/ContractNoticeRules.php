<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\Concerns;

use Illuminate\Validation\Rule;

/**
 * The notice period and installment fields of an employment contract, shared by the create and update requests.
 */
final class ContractNoticeRules
{
    /**
     * @return array<string, list<mixed>>
     */
    public static function rules(): array
    {
        $unit = ['nullable', Rule::in(['months', 'weeks', 'days'])];

        return [
            'notice_period_value' => ['nullable', 'integer', 'between:0,60', 'required_with:notice_period_unit'],
            'notice_period_unit' => [...$unit, 'required_with:notice_period_value'],
            'notice_period_employer_value' => ['nullable', 'integer', 'between:0,60', 'required_with:notice_period_employer_unit'],
            'notice_period_employer_unit' => [...$unit, 'required_with:notice_period_employer_value'],
            'notice_period_employee_value' => ['nullable', 'integer', 'between:0,60', 'required_with:notice_period_employee_unit'],
            'notice_period_employee_unit' => [...$unit, 'required_with:notice_period_employee_value'],
            'notice_period_basis' => ['sometimes', 'nullable', Rule::in(['co_335c', 'ccnl', 'contract', 'other'])],
            'installments_per_year' => ['sometimes', 'integer', Rule::in([12, 13, 14, 15])],
        ];
    }
}
