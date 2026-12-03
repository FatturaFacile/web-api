<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * ADR training certificate of a driver (CFP ADR / patentino): the number, the classes it covers and its expiry.
 *
 * @property string|null $employee_id
 * @property string $driver_name
 * @property string $cfp_adr_number
 * @property list<string> $cfp_adr_classes
 * @property CarbonInterface $cfp_adr_expiry_date
 */
final class AdrDriverCertificate extends BaseEnterpriseModel
{
    protected $table = 'adr_driver_certificates';

    protected function casts(): array
    {
        return [
            'cfp_adr_classes' => 'array',
            'cfp_adr_expiry_date' => 'date',
        ];
    }
}
