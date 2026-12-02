<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;

/**
 * Create or change an FX derivative contract (forward outright, swap, option collar).
 */
final class SaveFxContractRequest extends FormRequest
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
            'contract_code' => ['nullable', 'string', 'max:40'],
            'company_id' => ['nullable', 'uuid'],
            'bank_counterparty_id' => ['nullable', 'uuid'],
            'bank_counterparty_name' => ['nullable', 'string', 'max:160'],
            'instrument_type' => [$required, Rule::enum(InstrumentType::class)],
            'hedge_purpose' => [$required, Rule::enum(HedgePurpose::class)],
            'buy_currency' => [$required, 'string', 'size:3', 'alpha'],
            'sell_currency' => [$required, 'string', 'size:3', 'alpha', 'different:buy_currency'],
            'notional_amount' => [$required, 'numeric', 'gt:0'],
            'forward_strike_rate' => ['nullable', 'numeric', 'gt:0'],
            'spot_rate_at_inception' => ['nullable', 'numeric', 'gt:0'],
            'swap_points' => ['nullable', 'numeric'],
            'option_cap_rate' => ['nullable', 'numeric', 'gt:0'],
            'option_floor_rate' => ['nullable', 'numeric', 'gt:0'],
            'trade_date' => [$required, 'date'],
            'value_date' => [$required, 'date', 'after_or_equal:trade_date'],
            'maturity_date' => [$required, 'date', 'after_or_equal:value_date'],
            'hedged_item_description' => ['nullable', 'string', 'max:255'],
            'hedge_documentation' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
