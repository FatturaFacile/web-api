<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use LogicException;

/**
 * One entry of the consent log of a mandate. Entries are append only: they can neither be changed nor deleted.
 *
 * @property string $mandate_id
 * @property string $event
 * @property array<string, mixed>|null $payload
 * @property string|null $actor_id
 * @property CarbonInterface $occurred_at
 */
final class SddMandateEvent extends BaseEnterpriseModel
{
    public const string CONSENT = 'consent';

    public const string AMENDED = 'amended';

    public const string SUSPENDED = 'suspended';

    public const string REACTIVATED = 'reactivated';

    public const string REVOKED = 'revoked';

    public const string EXPIRED = 'expired';

    public const string DOCUMENT_ATTACHED = 'document_attached';

    public const string SEDA_SENT = 'seda_sent';

    public const string SEDA_RESPONSE = 'seda_response';

    public const string FIRST_COLLECTION = 'first_collection';

    public const string RETURNED = 'returned';

    protected $table = 'sdd_mandate_events';

    protected static function booted(): void
    {
        parent::booted();

        self::updating(static function (): never {
            throw new LogicException('The consent log of a mandate is append only.');
        });
        self::deleting(static function (): never {
            throw new LogicException('The consent log of a mandate is append only.');
        });
    }

    protected function casts(): array
    {
        return ['payload' => 'array', 'occurred_at' => 'datetime'];
    }
}
