<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Audit event of a perimeter: who changed or ran what.
 */
final class ConsAuditEvent extends BaseEnterpriseModel
{
    protected $table = 'cons_audit_events';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'payload' => 'array',
        ];
    }
}
