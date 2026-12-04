<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * Attach fixed assets, fleet vehicles or sites to a policy (one or many, as the drawer of the detected gaps sends them).
 */
final class AttachAssetsRequest extends FormRequest
{
    use InsuranceRules;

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
            'assets' => ['required', 'array', 'min:1', 'max:200'],
            'assets.*.asset_type' => ['required', Rule::enum(CoveredAssetType::class)],
            'assets.*.asset_id' => ['required', 'uuid', 'distinct:strict'],
            'assets.*.declared_value' => ['nullable', 'numeric', 'min:0'],
            'assets.*.sub_limit' => ['nullable', 'numeric', 'min:0'],
            'assets.*.coverage_start' => ['nullable', 'required_with:assets.*.coverage_end', 'date'],
            'assets.*.coverage_end' => ['nullable', 'date', 'after_or_equal:assets.*.coverage_start'],
        ];
    }
}
