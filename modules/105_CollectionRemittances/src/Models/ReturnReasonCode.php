<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Catalogue row of a return reason code (ISO 20022, CBI or LSV). Global rows (tenant_id null) are read-only reference data.
 *
 * @property string $code
 * @property string $source
 * @property string|null $iso_equivalent
 * @property string $label_key
 * @property bool $is_customer_fault
 * @property bool $is_retryable
 */
final class ReturnReasonCode extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'collection_return_reason_codes';

    protected function casts(): array
    {
        return ['is_customer_fault' => 'boolean', 'is_retryable' => 'boolean'];
    }
}
