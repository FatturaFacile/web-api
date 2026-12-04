<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Pre-approved reply template of a jurisdiction and language. System templates (tenant_id null, seeded) are global and read-only; a company may add its own.
 *
 * @property string $code
 * @property string $jurisdiction
 * @property string $locale
 * @property string $name
 * @property string $subject_template
 * @property string $body_template
 * @property array<int, string>|null $applicable_categories
 * @property array<int, string>|null $variables
 * @property bool $is_active
 * @property bool $is_system
 */
final class CertifiedReplyTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'certified_reply_templates';

    protected function casts(): array
    {
        return [
            'applicable_categories' => 'array',
            'variables' => 'array',
            'is_active' => 'boolean',
            'is_system' => 'boolean',
        ];
    }
}
