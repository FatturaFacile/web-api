<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * History of the expiry alerts sent for a certification: one row per document, threshold and expiry date, so an alert
 * is never sent twice (a renewed certificate has a new expiry date and alerts again).
 *
 * @property string $supplier_document_id
 * @property int $threshold_days
 */
final class CertificationAlert extends BaseEnterpriseModel
{
    protected $table = 'supplier_certification_alerts';

    protected function casts(): array
    {
        return [
            'threshold_days' => 'integer',
            'expires_at' => 'date',
            'sent_at' => 'datetime',
            'recipients_count' => 'integer',
        ];
    }
}
