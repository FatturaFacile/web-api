<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginAlertStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginDocumentType;

/**
 * Margin protection alert of one line of a quote or sales order whose margin, with the purchase cost converted at today's spot rate, is below
 * the required minimum. The document cannot be approved or confirmed until a manager unlocks the alert with a reason.
 *
 * @property MarginDocumentType $document_type
 * @property string $document_id
 * @property string $document_line_id
 * @property string|null $product_id
 * @property string $currency_code
 * @property string $selling_unit_price
 * @property string $purchase_cost_original
 * @property string $purchase_currency_code
 * @property string $spot_fx_rate_used
 * @property string $converted_purchase_cost
 * @property string $calculated_margin_pct
 * @property string $required_min_margin_pct
 * @property MarginAlertStatus $status
 * @property string|null $resolved_by_user_id
 * @property CarbonInterface|null $resolved_at
 * @property string|null $override_reason
 */
final class MarginGuardAlert extends BaseEnterpriseModel
{
    protected $table = 'margin_guard_alerts';

    protected function casts(): array
    {
        return [
            'document_type' => MarginDocumentType::class,
            'selling_unit_price' => 'decimal:4',
            'purchase_cost_original' => 'decimal:4',
            'spot_fx_rate_used' => 'decimal:6',
            'converted_purchase_cost' => 'decimal:4',
            'calculated_margin_pct' => 'decimal:4',
            'required_min_margin_pct' => 'decimal:4',
            'status' => MarginAlertStatus::class,
            'resolved_at' => 'datetime',
        ];
    }
}
