<?php

declare(strict_types=1);

namespace Modules\Associations\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * The cumulative annual certificate of the donations of one donor: Spendenbescheinigung in Switzerland, ricevuta per erogazioni liberali in Italy.
 * The holder (name, tax code, address) is a snapshot taken when it is issued. A wrong one is cancelled and keeps its number.
 *
 * @property string $id
 * @property string $donor_id
 * @property int $fiscal_year
 * @property string $certificate_number
 * @property string $jurisdiction
 * @property string $total_deductible_amount
 * @property string $total_non_deductible_amount
 * @property ?Carbon $cancelled_at
 */
final class DonorTaxCertificate extends AssociationRecord
{
    protected $table = 'assoc_donor_tax_certificates';

    protected function casts(): array
    {
        return [
            'total_deductible_amount' => 'decimal:2',
            'total_non_deductible_amount' => 'decimal:2',
            'issued_on' => 'date',
            'cancelled_at' => 'datetime',
            'holder' => 'encrypted:array',
        ];
    }

    public function donor(): BelongsTo
    {
        return $this->belongsTo(Donor::class, 'donor_id');
    }
}
