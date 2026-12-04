<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;

/**
 * Extended master data of a supplier with the Swiss (UID, QR-IBAN, SUVA, AVS) and Italian (partita IVA, SDI, split
 * payment, ritenuta d'acconto) fiscal and banking attributes.
 *
 * @property string $supplier_id
 * @property string $country_code
 * @property string $legal_name
 * @property string|null $trade_name
 * @property string $supplier_type
 * @property string|null $uid_number
 * @property string|null $partita_iva
 * @property string|null $codice_fiscale
 * @property string|null $iban
 * @property bool $is_qr_iban
 * @property array<string, mixed>|null $lookup_payload
 * @property Carbon|null $zefix_verified_at
 * @property Carbon|null $vies_verified_at
 */
final class SupplierProfile extends BaseEnterpriseModel
{
    protected $table = 'supplier_master_profiles';

    protected function casts(): array
    {
        return [
            'minimum_order_value' => 'decimal:2',
            'lead_time_days' => 'integer',
            'ch_vat_liable' => 'boolean',
            'ch_vat_rate' => 'decimal:2',
            'is_qr_iban' => 'boolean',
            'split_payment' => 'boolean',
            'withholding_enabled' => 'boolean',
            'withholding_rate' => 'decimal:2',
            'withholding_taxable_base_percent' => 'decimal:2',
            'pension_fund_enabled' => 'boolean',
            'pension_fund_rate' => 'decimal:2',
            'virtual_stamp_duty' => 'boolean',
            'zefix_verified_at' => 'datetime',
            'vies_verified_at' => 'datetime',
            'lookup_payload' => 'array',
        ];
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }
}
