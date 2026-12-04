<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Services\SecuritiesMath;

/**
 * Create or change a securities position.
 */
final class SaveHoldingRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'company_id' => ['nullable', 'uuid'],
            'custody_bank_account_id' => ['nullable', 'uuid'],
            'isin_code' => [$required, 'string', 'size:12'],
            'security_name' => [$required, 'string', 'max:160'],
            'issuer_name' => ['nullable', 'string', 'max:160'],
            'currency' => [$required, 'string', 'size:3', 'alpha'],
            'asset_class' => [$required, Rule::enum(AssetClass::class)],
            'coupon_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'coupon_frequency' => ['nullable', Rule::in(array_keys(SecuritiesMath::FREQUENCIES))],
            'purchase_date' => ['nullable', 'date'],
            'maturity_date' => ['nullable', 'date', 'after_or_equal:purchase_date'],
        ];
    }
}
