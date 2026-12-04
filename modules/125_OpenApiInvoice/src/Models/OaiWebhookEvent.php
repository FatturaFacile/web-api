<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\OpenApiInvoice\Domain\Enums\WebhookStatus;

/**
 * Idempotent inbox of the callbacks of OpenAPI.com: one row per distinct delivery (dedup_key), processed once.
 *
 * @property string $dedup_key
 * @property string $event
 * @property string|null $resource invoice | receipt | store | other
 * @property string|null $remote_id
 * @property WebhookStatus $status
 * @property int $attempts
 * @property array<string, mixed>|null $payload
 * @property string|null $error_message
 * @property Carbon $received_at
 * @property Carbon|null $processed_at
 */
final class OaiWebhookEvent extends BaseEnterpriseModel
{
    protected $table = 'oai_webhook_events';

    protected function casts(): array
    {
        return [
            'status' => WebhookStatus::class,
            'attempts' => 'integer',
            'payload' => 'array',
            'received_at' => 'datetime',
            'processed_at' => 'datetime',
        ];
    }
}
