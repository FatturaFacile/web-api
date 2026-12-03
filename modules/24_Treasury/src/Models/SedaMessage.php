<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A SEDA (SEPA Electronic Database Alignment) message exchanged with the debtor bank about a mandate: activation,
 * modification or cancellation request and the bank response.
 *
 * @property string $mandate_id
 * @property string $direction
 * @property string $message_type
 * @property string $status
 * @property string $reference
 * @property string|null $response_code
 * @property string|null $payload
 * @property CarbonInterface|null $processed_at
 */
final class SedaMessage extends BaseEnterpriseModel
{
    public const string OUTBOUND = 'outbound';

    public const string INBOUND = 'inbound';

    public const string ACTIVATION = 'activation';

    public const string MODIFICATION = 'modification';

    public const string CANCELLATION = 'cancellation';

    public const string RESPONSE = 'response';

    public const string PENDING = 'pending';

    public const string ACCEPTED = 'accepted';

    public const string REJECTED = 'rejected';

    protected $table = 'seda_messages';

    protected function casts(): array
    {
        return ['processed_at' => 'datetime'];
    }
}
