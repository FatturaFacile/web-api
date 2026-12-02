<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;

/**
 * Position of the securities and liquidity investment portfolio (dossier titoli): time deposits, bonds, money market funds, equities.
 *
 * @property string|null $company_id
 * @property string|null $custody_bank_account_id
 * @property string $isin_code
 * @property string $security_name
 * @property string|null $issuer_name
 * @property string $currency
 * @property AssetClass $asset_class
 * @property string $quantity_nominal
 * @property string $average_purchase_price
 * @property string $current_market_price
 * @property CarbonInterface|null $price_date
 * @property string $accrued_coupon_rateo
 * @property string|null $coupon_rate
 * @property string $coupon_frequency
 * @property CarbonInterface|null $purchase_date
 * @property CarbonInterface|null $maturity_date
 * @property string $unrealized_pnl
 * @property string $realized_pnl
 * @property string $income_received
 * @property string $status
 */
final class SecuritiesInvestmentPortfolio extends BaseEnterpriseModel
{
    protected $table = 'fxh_securities_holdings';

    protected function casts(): array
    {
        return [
            'asset_class' => AssetClass::class,
            'quantity_nominal' => 'decimal:4',
            'average_purchase_price' => 'decimal:6',
            'current_market_price' => 'decimal:6',
            'price_date' => 'date',
            'accrued_coupon_rateo' => 'decimal:2',
            'coupon_rate' => 'decimal:4',
            'purchase_date' => 'date',
            'maturity_date' => 'date',
            'unrealized_pnl' => 'decimal:2',
            'realized_pnl' => 'decimal:2',
            'income_received' => 'decimal:2',
        ];
    }

    /** @return HasMany<SecuritiesTransaction, $this> */
    public function transactions(): HasMany
    {
        return $this->hasMany(SecuritiesTransaction::class, 'holding_id');
    }
}
