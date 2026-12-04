<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\DayCountConvention;
use Modules\FxHedgingTreasury\Domain\Enums\PoolingType;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourEnforcement;

/**
 * Create or change a group cash pool structure.
 */
final class SaveCashPoolRequest extends FormRequest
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
        $rule = static fn (string $field): array => [
            $field => [$required, 'array'],
            $field.'.reference_rate' => ['nullable', 'string', 'max:30'],
            $field.'.reference_rate_percent' => ['nullable', 'numeric', 'min:-5', 'max:100'],
            $field.'.spread_bps' => ['nullable', 'integer', 'min:-1000', 'max:5000'],
            $field.'.floor_percent' => ['nullable', 'numeric', 'min:-5', 'max:100'],
        ];

        return [
            'pool_code' => ['nullable', 'string', 'max:40'],
            'pool_name' => [$required, 'string', 'max:160'],
            'group_holding_company_id' => [$required, 'uuid'],
            'currency' => [$required, 'string', 'size:3', 'alpha'],
            'header_master_account_id' => [$required, 'uuid'],
            'pooling_type' => [$required, Rule::enum(PoolingType::class)],
            'target_balance_amount' => ['nullable', 'numeric', 'min:0', 'required_if:pooling_type,target_balancing'],
            'day_count_convention' => ['nullable', Rule::enum(DayCountConvention::class)],
            'quarter_liquidation_schedule' => ['nullable', 'array'],
            'safe_harbour_enforcement' => ['nullable', Rule::enum(SafeHarbourEnforcement::class)],
            ...$rule('intercompany_lending_rate_rule'),
            ...$rule('intercompany_borrowing_rate_rule'),
        ];
    }
}
