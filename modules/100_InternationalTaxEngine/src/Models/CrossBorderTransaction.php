<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A cross-border document line in the threshold and return ledger (a credit note stores negative amounts).
 *
 * @property string|null $invoice_id
 * @property string $document_number
 * @property string $document_type
 * @property Carbon $transaction_date
 * @property Carbon $supply_date
 * @property string $seller_country
 * @property string $ship_to_country
 * @property string $buyer_type
 * @property string $product_tax_group
 * @property string $regime
 * @property string|null $vat_code
 * @property string|null $tax_category
 * @property string|null $sdi_natura_code_it
 * @property string $currency
 * @property string $net_amount
 * @property string $net_amount_eur
 * @property string $net_amount_chf
 * @property string $vat_rate
 * @property string $vat_amount_eur
 * @property bool $lipe_excluded
 * @property string|null $oss_return_id
 */
final class CrossBorderTransaction extends BaseEnterpriseModel
{
    protected $table = 'tax_engine_cross_border_transactions';

    protected function casts(): array
    {
        return [
            'transaction_date' => 'date',
            'supply_date' => 'date',
            'net_amount' => 'decimal:2',
            'net_amount_eur' => 'decimal:2',
            'net_amount_chf' => 'decimal:2',
            'vat_rate' => 'decimal:3',
            'vat_amount_eur' => 'decimal:2',
            'lipe_excluded' => 'boolean',
        ];
    }
}
