<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Financial communication (LI = periodic VAT settlement, DF = invoice data) sent through Aruba.
 *
 * @property string $comunication_type
 * @property string|null $request_id
 * @property string|null $file_name
 * @property string|null $file_id
 * @property string $status
 * @property string|null $result
 * @property string|null $notify_result
 * @property string|null $elaborated_result
 * @property CarbonInterface|null $receipt_at
 * @property bool $pdd_available
 * @property string|null $pdd_path
 * @property string|null $error
 * @property string|null $source_path
 * @property CarbonInterface|null $submitted_at
 * @property CarbonInterface|null $last_checked_at
 * @property array<string, mixed>|null $payload
 */
final class ArubaFinancialCommunication extends BaseEnterpriseModel
{
    protected $table = 'aruba_financial_communications';

    protected function casts(): array
    {
        return [
            'pdd_available' => 'boolean',
            'receipt_at' => 'datetime',
            'submitted_at' => 'datetime',
            'last_checked_at' => 'datetime',
            'payload' => 'array',
        ];
    }
}
