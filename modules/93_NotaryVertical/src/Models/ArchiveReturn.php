<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Monthly return to the district notarial archive (prospetto mensile).
 *
 * @property string $notary_code
 * @property int $year
 * @property int $month
 * @property int $entries_count
 * @property string $total_declared_value
 * @property string $total_repertory_fees
 * @property string $total_archive_tax
 * @property string $total_cassa
 * @property array<string, mixed>|null $series_summary
 * @property CarbonInterface $generated_at
 */
final class ArchiveReturn extends BaseEnterpriseModel
{
    protected $table = 'notary_archive_monthly_returns';

    protected function casts(): array
    {
        return [
            'year' => 'integer',
            'month' => 'integer',
            'entries_count' => 'integer',
            'series_summary' => 'array',
            'generated_at' => 'datetime',
            'total_declared_value' => 'decimal:2',
            'total_repertory_fees' => 'decimal:2',
            'total_archive_tax' => 'decimal:2',
            'total_cassa' => 'decimal:2',
        ];
    }
}
