<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * One run of the syndicate split billing of a horse for a period.
 *
 * @property string $dossier_id
 * @property Carbon $period_from
 * @property Carbon $period_to
 * @property string $jurisdiction
 * @property string|null $created_by
 */
final class InvoiceBatch extends BaseEnterpriseModel
{
    protected $table = 'equine_syndicate_invoice_batches';

    protected function casts(): array
    {
        return [
            'period_from' => 'date:Y-m-d',
            'period_to' => 'date:Y-m-d',
        ];
    }

    /**
     * @return HasMany<SyndicateInvoice, $this>
     */
    public function invoices(): HasMany
    {
        return $this->hasMany(SyndicateInvoice::class, 'batch_id');
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'dossier_id');
    }
}
