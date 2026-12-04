<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Raw record of a callback received from Aruba (idempotent by endpoint + payload hash).
 *
 * @property string $endpoint
 * @property string $idempotency_key
 * @property string|null $aruba_username
 * @property array<string, mixed>|null $headers
 * @property string|null $payload
 * @property string|null $source_ip
 * @property bool $signature_valid
 * @property string $state received|processed|failed|duplicate
 * @property string|null $error
 * @property CarbonInterface|null $processed_at
 */
final class ArubaWebhookLog extends BaseEnterpriseModel
{
    protected $table = 'aruba_webhook_logs';

    protected function casts(): array
    {
        return ['headers' => 'array', 'signature_valid' => 'boolean', 'processed_at' => 'datetime'];
    }
}
