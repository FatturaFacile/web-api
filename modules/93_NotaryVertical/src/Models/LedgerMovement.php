<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NotaryVertical\Domain\Enums\LedgerAccount;
use Modules\NotaryVertical\Domain\Enums\LedgerBucket;
use Modules\NotaryVertical\Domain\Enums\LedgerDirection;
use Modules\NotaryVertical\Domain\Enums\LedgerMovementType;

/**
 * Movement of the dedicated account ex art. 1 cc. 63-67 L. 147/2013 (Klientengeldkonto in Switzerland) or of the ordinary studio account.
 *
 * @property string $dossier_id
 * @property string|null $contact_id
 * @property LedgerMovementType $movement_type
 * @property LedgerBucket $bucket
 * @property LedgerAccount $account
 * @property LedgerDirection $direction
 * @property string $amount
 * @property CarbonInterface $value_date
 * @property string|null $bank_reference
 * @property string|null $counterparty
 * @property string|null $mui_submission_id
 * @property string|null $escrow_deposit_id
 * @property string|null $payment_group
 * @property string|null $notes
 */
final class LedgerMovement extends BaseEnterpriseModel
{
    protected $table = 'notary_dedicated_account_l147_movements';

    protected function casts(): array
    {
        return [
            'movement_type' => LedgerMovementType::class,
            'bucket' => LedgerBucket::class,
            'account' => LedgerAccount::class,
            'direction' => LedgerDirection::class,
            'value_date' => 'date',
            'amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<DeedDossier, $this> */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(DeedDossier::class, 'dossier_id');
    }
}
