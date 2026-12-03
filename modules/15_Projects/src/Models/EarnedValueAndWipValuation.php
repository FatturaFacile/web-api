<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Projects\Enums\WipAccountingStandard;

/**
 * @property string $id
 * @property string $tenant_id
 * @property string $project_id
 * @property CarbonInterface $as_of_date
 * @property string $pv_bcws
 * @property string $ev_bcwp
 * @property string $ac_acwp
 * @property string $cv
 * @property string $sv
 * @property string $cpi
 * @property string $spi
 * @property string $etc
 * @property string $eac
 * @property string $poc_pct
 * @property string $accrued_wip_asset_amount
 * @property string $deferred_revenue_liability_amount
 * @property string $onerous_contract_loss_provision_amount
 * @property WipAccountingStandard $standard_applied
 * @property string|null $journal_entry_id
 * @property array<string, mixed>|null $tax_schedule_payload
 * @property bool $cfo_red_alert_triggered
 */
final class EarnedValueAndWipValuation extends BaseEnterpriseModel
{
    protected $table = 'earned_value_wip_valuations';

    protected $fillable = [
        'tenant_id',
        'project_id',
        'as_of_date',
        'pv_bcws',
        'ev_bcwp',
        'ac_acwp',
        'cv',
        'sv',
        'cpi',
        'spi',
        'etc',
        'eac',
        'poc_pct',
        'accrued_wip_asset_amount',
        'deferred_revenue_liability_amount',
        'onerous_contract_loss_provision_amount',
        'standard_applied',
        'journal_entry_id',
        'tax_schedule_payload',
        'cfo_red_alert_triggered',
    ];

    protected function casts(): array
    {
        return [
            'as_of_date' => 'date',
            'pv_bcws' => 'decimal:4',
            'ev_bcwp' => 'decimal:4',
            'ac_acwp' => 'decimal:4',
            'cv' => 'decimal:4',
            'sv' => 'decimal:4',
            'cpi' => 'decimal:4',
            'spi' => 'decimal:4',
            'etc' => 'decimal:4',
            'eac' => 'decimal:4',
            'poc_pct' => 'decimal:4',
            'accrued_wip_asset_amount' => 'decimal:4',
            'deferred_revenue_liability_amount' => 'decimal:4',
            'onerous_contract_loss_provision_amount' => 'decimal:4',
            'standard_applied' => WipAccountingStandard::class,
            'tax_schedule_payload' => 'array',
            'cfo_red_alert_triggered' => 'boolean',
        ];
    }

    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }
}
