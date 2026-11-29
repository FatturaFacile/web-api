<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\RepertorySeries;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;

/**
 * Entry of the notarial repertory: immutable once written (no update, no delete), numbered without gaps by RepertoryNumbering.
 *
 * @property string $dossier_id
 * @property string $notary_code
 * @property RepertorySeries $series
 * @property int $year
 * @property int $repertory_number
 * @property int|null $collection_number
 * @property CarbonInterface $entry_date
 * @property Jurisdiction $jurisdiction
 * @property string $legal_nature
 * @property string $parties_summary
 * @property string $declared_value
 * @property string $repertory_fee
 * @property string $archive_tax
 * @property string $cassa_contribution
 * @property string $cantonal_duties
 */
final class RepertoryEntry extends BaseEnterpriseModel
{
    protected $table = 'notary_repertory_entries';

    protected static function booted(): void
    {
        parent::booted();

        self::updating(static function (): never {
            throw NotaryException::because('repertory_immutable');
        });
        self::deleting(static function (): never {
            throw NotaryException::because('repertory_immutable');
        });
    }

    protected function casts(): array
    {
        return [
            'series' => RepertorySeries::class,
            'jurisdiction' => Jurisdiction::class,
            'year' => 'integer',
            'repertory_number' => 'integer',
            'collection_number' => 'integer',
            'entry_date' => 'date',
            'declared_value' => 'decimal:2',
            'repertory_fee' => 'decimal:2',
            'archive_tax' => 'decimal:2',
            'cassa_contribution' => 'decimal:2',
            'cantonal_duties' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<DeedDossier, $this> */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(DeedDossier::class, 'dossier_id');
    }
}
