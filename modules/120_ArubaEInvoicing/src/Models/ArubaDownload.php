<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Asynchronous bulk download requested to Aruba (chapters 8.6, 9.5 and 10).
 *
 * @property string $direction
 * @property list<string> $invoice_ids
 * @property list<string> $types
 * @property string|null $job_id
 * @property string $status requested|ready|failed
 * @property string|null $storage_path
 * @property string|null $error
 * @property CarbonInterface|null $requested_at
 * @property CarbonInterface|null $completed_at
 */
final class ArubaDownload extends BaseEnterpriseModel
{
    protected $table = 'aruba_downloads';

    protected function casts(): array
    {
        return ['invoice_ids' => 'array', 'types' => 'array', 'requested_at' => 'datetime', 'completed_at' => 'datetime'];
    }
}
