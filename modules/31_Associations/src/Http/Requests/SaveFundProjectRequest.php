<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Associations\Enums\FundType;
use Modules\Associations\Support\TenantRules;

final class SaveFundProjectRequest extends FormRequest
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
        $id = $this->route('id');
        $create = $id === null;

        return [
            'code' => [$create ? 'required' : 'sometimes', 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', TenantRules::unique('assoc_fund_projects', 'code', $create ? null : (string) $id)],
            'name' => [$create ? 'required' : 'sometimes', 'string', 'max:255'],
            'description' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'fund_type' => [$create ? 'required' : 'sometimes', Rule::enum(FundType::class)],
            'target_amount' => ['sometimes', 'nullable', 'regex:/^\d{1,12}(\.\d{1,2})?$/'],
            'starts_on' => ['sometimes', 'nullable', 'date'],
            'ends_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:starts_on'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
