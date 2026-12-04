<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Immutable snapshot of a template taken on every save, the source of the history and of the one-click rollback.
 *
 * @property string $template_id
 * @property int $version_number
 * @property array<string, mixed> $layout_schema_json
 * @property string|null $css_print_styles
 * @property list<array<string, mixed>>|null $protected_zones_snapshot_json
 * @property array<string, mixed>|null $geometry_snapshot_json
 * @property string|null $change_summary
 * @property string|null $created_by
 * @property CarbonInterface|null $created_at
 */
final class PrintDocumentTemplateVersion extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'print_document_template_versions';

    protected function casts(): array
    {
        return [
            'version_number' => 'integer',
            'layout_schema_json' => 'array',
            'protected_zones_snapshot_json' => 'array',
            'geometry_snapshot_json' => 'array',
        ];
    }

    /** @return BelongsTo<PrintDocumentTemplate, $this> */
    public function template(): BelongsTo
    {
        return $this->belongsTo(PrintDocumentTemplate::class, 'template_id');
    }
}
