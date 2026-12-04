<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Proposal of an MRN lot created from an accepted customs import declaration: pending until the warehouse keeper confirms it
 * into a warehouse authorization (registered) or rejects it.
 *
 * @property string $customs_declaration_id
 * @property string $customs_declaration_item_id
 * @property string $trigger
 * @property string $mrn
 * @property int $mrn_item_number
 * @property string|null $product_id
 * @property string $taric_hs_code
 * @property string|null $country_of_origin
 * @property bool $preferential_origin
 * @property string|null $suggested_quantity
 * @property string $net_weight_kg
 * @property string $gross_weight_kg
 * @property string $customs_statistical_value
 * @property string|null $duty_rate_percent
 * @property Carbon $entry_date
 * @property string|null $suggested_authorization_id
 * @property string $status
 * @property string|null $bonded_mrn_lot_id
 * @property string|null $failure_reason
 */
final class BondedMrnLotProposal extends BaseEnterpriseModel
{
    public const string Pending = 'pending';

    public const string Registered = 'registered';

    public const string Rejected = 'rejected';

    protected $table = 'customs_bonded_mrn_lot_proposals';

    protected function casts(): array
    {
        return [
            'entry_date' => 'date',
            'preferential_origin' => 'boolean',
            'mrn_item_number' => 'integer',
            'suggested_quantity' => 'decimal:4',
            'net_weight_kg' => 'decimal:3',
            'gross_weight_kg' => 'decimal:3',
            'customs_statistical_value' => 'decimal:2',
            'duty_rate_percent' => 'decimal:4',
        ];
    }
}
