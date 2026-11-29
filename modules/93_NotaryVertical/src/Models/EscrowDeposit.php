<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NotaryVertical\Domain\Enums\EscrowStatus;

/**
 * Price deposit (deposito prezzo) held for the seller under the suspensive condition of a clean mortgage transcription.
 *
 * @property string $dossier_id
 * @property string $amount
 * @property string $beneficiary
 * @property string|null $beneficiary_iban
 * @property EscrowStatus $status
 * @property CarbonInterface|null $clean_transcription_verified_at
 * @property CarbonInterface|null $released_at
 * @property string|null $released_by
 * @property string $interest_accrued
 */
final class EscrowDeposit extends BaseEnterpriseModel
{
    protected $table = 'notary_escrow_deposits';

    protected function casts(): array
    {
        return ['status' => EscrowStatus::class, 'clean_transcription_verified_at' => 'datetime', 'released_at' => 'datetime', 'amount' => 'decimal:2', 'interest_accrued' => 'decimal:2'];
    }

    /** @return BelongsTo<DeedDossier, $this> */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(DeedDossier::class, 'dossier_id');
    }
}
