<?php

declare(strict_types=1);

namespace Modules\Transportation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A typed surcharge of a carrier, optionally limited to one tariff table: a percent of the base amount or a fixed amount. The types adr, tail_lift, island
 * and toll apply when the shipment asks for them; fuel and other always apply while the surcharge is active.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $carrier_id
 * @property string|null $tariff_table_id
 * @property string $surcharge_type
 * @property string $calc_mode
 * @property string $value
 * @property string|null $label
 * @property bool $is_active
 */
final class TmsTariffSurcharge extends BaseEnterpriseModel
{
    /** @var list<string> */
    public const array Types = ['adr', 'tail_lift', 'island', 'toll', 'fuel', 'other'];

    /** Types that only apply when the shipment asks for them. */
    public const array OnRequest = ['adr', 'tail_lift', 'island', 'toll'];

    /** @var list<string> */
    public const array Modes = ['percent', 'fixed'];

    public const string Percent = 'percent';

    public const string Fixed = 'fixed';

    protected $table = 'tms_tariff_surcharges';

    protected function casts(): array
    {
        return [
            'value' => 'decimal:4',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<TmsCarrier, $this>
     */
    public function carrier(): BelongsTo
    {
        return $this->belongsTo(TmsCarrier::class, 'carrier_id');
    }

    /**
     * @return BelongsTo<TmsTariffTable, $this>
     */
    public function tariffTable(): BelongsTo
    {
        return $this->belongsTo(TmsTariffTable::class, 'tariff_table_id');
    }
}
