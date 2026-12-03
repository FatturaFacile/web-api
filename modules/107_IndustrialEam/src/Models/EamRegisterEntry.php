<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use LogicException;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;

/**
 * Entry of the safety compliance register (SUVA / EKAS or D.Lgs. 81/08 Art. 71). The register is append only and hash chained: an entry can neither be
 * changed nor deleted, and its hash covers the hash of the previous entry of the company and jurisdiction.
 *
 * @property string $asset_id
 * @property string|null $work_order_id
 * @property string|null $schedule_id
 * @property Jurisdiction $jurisdiction
 * @property string $regulation_reference
 * @property string $inspection_type
 * @property array<string, mixed> $checklist_snapshot_json
 * @property InspectionOutcome $outcome
 * @property CarbonInterface|null $next_mandatory_inspection_date
 * @property string $inspector_name
 * @property string|null $inspector_license_or_body
 * @property string|null $notes
 * @property string|null $previous_hash
 * @property string $entry_hash
 * @property string $digital_signature_payload
 * @property CarbonInterface $signed_at
 * @property string|null $signed_by
 */
final class EamRegisterEntry extends BaseEnterpriseModel
{
    protected $table = 'ieam_register_entries';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw new LogicException('The safety compliance register is immutable.');
        });
        self::deleting(static function (): never {
            throw new LogicException('The safety compliance register is immutable.');
        });
    }

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'outcome' => InspectionOutcome::class,
            'checklist_snapshot_json' => 'array',
            'next_mandatory_inspection_date' => 'date',
            'signed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(EamAsset::class, 'asset_id');
    }

    /**
     * @return BelongsTo<EamWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(EamWorkOrder::class, 'work_order_id');
    }
}
