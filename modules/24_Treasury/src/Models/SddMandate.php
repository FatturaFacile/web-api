<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * A SEPA Direct Debit mandate signed by a customer. The mandate reference (RUM, `MndtId`) is unique per company; the
 * scheme is CORE or B2B. Every consent, amendment, suspension and revocation is written to the immutable event log.
 *
 * @property string $customer_id
 * @property string|null $bank_account_id
 * @property string $mandate_reference
 * @property string $scheme
 * @property string $sequence_mode
 * @property bool $is_final
 * @property string $status
 * @property CarbonInterface $signature_date
 * @property CarbonInterface|null $valid_until
 * @property string $debtor_name
 * @property string $debtor_iban
 * @property string|null $debtor_bic
 * @property string|null $creditor_identifier
 * @property int $notice_days
 * @property int $collections_count
 * @property CarbonInterface|null $first_submitted_at
 * @property CarbonInterface|null $last_collection_date
 * @property string|null $previous_mandate_reference
 * @property string|null $previous_debtor_iban
 * @property int $amendment_count
 * @property string $seda_status
 * @property string|null $document_name
 * @property string|null $document_path
 * @property CarbonInterface|null $suspended_at
 * @property CarbonInterface|null $revoked_at
 * @property string|null $revocation_reason
 * @property string|null $created_by
 */
final class SddMandate extends BaseEnterpriseModel
{
    public const string CORE = 'CORE';

    public const string B2B = 'B2B';

    /** @var list<string> */
    public const array SCHEMES = [self::CORE, self::B2B];

    public const string RECURRENT = 'RECURRENT';

    public const string ONE_OFF = 'ONE_OFF';

    public const string ACTIVE = 'active';

    public const string SUSPENDED = 'suspended';

    public const string REVOKED = 'revoked';

    public const string EXPIRED = 'expired';

    /** @var list<string> */
    public const array STATUSES = [self::ACTIVE, self::SUSPENDED, self::REVOKED, self::EXPIRED];

    public const string SEDA_NOT_SENT = 'not_sent';

    public const string SEDA_PENDING = 'pending';

    public const string SEDA_CONFIRMED = 'confirmed';

    public const string SEDA_REJECTED = 'rejected';

    protected $table = 'sdd_mandates';

    protected function casts(): array
    {
        return [
            'is_final' => 'boolean',
            'signature_date' => 'date',
            'valid_until' => 'date',
            'first_submitted_at' => 'datetime',
            'last_collection_date' => 'date',
            'suspended_at' => 'datetime',
            'revoked_at' => 'datetime',
            'notice_days' => 'integer',
            'collections_count' => 'integer',
            'amendment_count' => 'integer',
        ];
    }

    /**
     * @return HasMany<SddMandateEvent, $this>
     */
    public function events(): HasMany
    {
        return $this->hasMany(SddMandateEvent::class, 'mandate_id')->orderBy('occurred_at')->orderBy('id');
    }

    public function isCollectable(?CarbonInterface $on = null): bool
    {
        $on ??= now();

        return $this->status === self::ACTIVE && ($this->valid_until === null || $this->valid_until->greaterThanOrEqualTo($on->copy()->startOfDay()));
    }
}
