<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;

/**
 * Unbilled expense of a horse (boarding, veterinary, medication, farrier, reproduction) billed pro rata to the syndicate owners.
 *
 * @property string $dossier_id
 * @property ExpenseSource $source
 * @property string $description
 * @property Carbon $expense_date
 * @property string $amount_net
 * @property string $vat_rate
 * @property string|null $origin_type
 * @property string|null $origin_id
 * @property string|null $batch_id
 * @property Carbon|null $billed_at
 */
final class BillableExpense extends BaseEnterpriseModel
{
    protected $table = 'equine_billable_expenses';

    protected function casts(): array
    {
        return [
            'source' => ExpenseSource::class,
            'expense_date' => 'date:Y-m-d',
            'amount_net' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'billed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'dossier_id');
    }
}
