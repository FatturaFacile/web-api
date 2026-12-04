<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * One call to the OpenAPI.com Invoice API with its redacted request and response summary (audit and troubleshooting).
 *
 * @property string $method
 * @property string $path
 * @property string $environment
 * @property int|null $status_code
 * @property bool $success
 * @property int $attempts
 * @property int $duration_ms
 * @property array<string, mixed>|null $request_summary
 * @property array<string, mixed>|null $response_summary
 * @property string|null $error_message
 */
final class OaiApiLog extends BaseEnterpriseModel
{
    protected $table = 'oai_api_logs';

    protected function casts(): array
    {
        return ['success' => 'boolean', 'attempts' => 'integer', 'duration_ms' => 'integer', 'status_code' => 'integer', 'request_summary' => 'array', 'response_summary' => 'array'];
    }
}
