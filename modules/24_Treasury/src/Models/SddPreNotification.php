<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The advance notice a debtor receives before a direct debit (EPC rulebook: at least 14 calendar days before the
 * collection date unless the mandate agrees another period). Records what was announced, to whom, how and when.
 *
 * @property string $mandate_id
 * @property string $receivable_item_id
 * @property string $mandate_reference
 * @property string $amount
 * @property string $currency
 * @property CarbonInterface $collection_date
 * @property string $channel
 * @property string|null $recipient
 * @property string $status
 * @property int $notice_days
 * @property string|null $body
 * @property string|null $error
 * @property CarbonInterface $notified_at
 */
final class SddPreNotification extends BaseEnterpriseModel
{
    public const string SENT = 'sent';

    public const string FAILED = 'failed';

    public const string CHANNEL_EMAIL = 'email';

    public const string CHANNEL_DOCUMENT = 'document';

    protected $table = 'sdd_prenotifications';

    protected function casts(): array
    {
        return [
            'amount' => 'decimal:2',
            'collection_date' => 'date',
            'notified_at' => 'datetime',
            'notice_days' => 'integer',
        ];
    }
}
