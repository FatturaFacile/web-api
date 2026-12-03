<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IntellectualProperty\Domain\Enums\AwardRegime;
use Modules\IntellectualProperty\Domain\Enums\InventionCategory;
use Modules\IntellectualProperty\Domain\Enums\IpCurrency;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Preview, create or change the fair compensation of an employee inventor (Art. 64 CPI / Art. 332 CO).
 */
final class AwardRequest extends FormRequest
{
    use TenantRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'legal_regime' => ['required', Rule::enum(AwardRegime::class)],
            'invention_category' => ['required', Rule::enum(InventionCategory::class)],
            'patent_value' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'annual_salary' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'company_contribution_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'contribution_percentage' => ['required', 'numeric', 'min:0.01', 'max:100'],
            'salary_inclusion_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'employee_id' => ['nullable', 'uuid', $this->existsInTenant('hr_employees')],
            'external_inventor_name' => ['nullable', 'string', 'max:160'],
            'currency' => ['nullable', Rule::enum(IpCurrency::class)],
        ];
    }
}
