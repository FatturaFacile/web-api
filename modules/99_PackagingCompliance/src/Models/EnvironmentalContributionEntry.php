<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Contribution booked on a sales document (the evidence the periodic declarations aggregate): one row per scheme, tariff code and document.
 *
 * @property string $document_type
 * @property string $document_id
 * @property string|null $invoice_item_id
 * @property Carbon $document_date
 * @property string|null $contact_id
 * @property string|null $contact_country
 * @property string $country_iso
 * @property string $scheme
 * @property string $tariff_code
 * @property string|null $material
 * @property string $weight_kg
 * @property string $units
 * @property string|null $rate_per_kg
 * @property string|null $rate_per_unit
 * @property string $gross_amount
 * @property string $exempt_amount
 * @property string $net_amount
 * @property string $exempt_weight_kg
 * @property string $exemption_percentage
 * @property string|null $conai_status
 * @property string $display_mode
 * @property string $currency
 */
final class EnvironmentalContributionEntry extends BaseEnterpriseModel
{
    protected $table = 'environmental_contribution_entries';

    protected function casts(): array
    {
        return [
            'document_date' => 'date',
            'weight_kg' => 'decimal:6',
            'units' => 'decimal:4',
            'rate_per_kg' => 'decimal:6',
            'rate_per_unit' => 'decimal:4',
            'gross_amount' => 'decimal:4',
            'exempt_amount' => 'decimal:4',
            'net_amount' => 'decimal:4',
            'exempt_weight_kg' => 'decimal:6',
            'exemption_percentage' => 'decimal:2',
        ];
    }
}
