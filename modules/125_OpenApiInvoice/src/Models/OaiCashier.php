<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A cashier of the e-receipt flow (IT-cashiers).
 *
 * @property string $remote_id
 * @property string|null $fiscal_id
 * @property string $name
 * @property string $email
 * @property string|null $status
 */
final class OaiCashier extends BaseEnterpriseModel
{
    protected $table = 'oai_cashiers';
}
