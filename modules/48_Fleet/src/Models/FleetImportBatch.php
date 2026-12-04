<?php

declare(strict_types=1);

namespace Modules\Fleet\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A fuel card or Telepass file that was imported: the counts of its rows and the rows that were refused.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $provider
 * @property string|null $source_filename
 * @property string $file_hash
 * @property int $total_rows
 * @property int $imported_rows
 * @property int $duplicate_rows
 * @property int $error_rows
 * @property array<int, array<string, mixed>>|null $errors
 * @property array<string, string>|null $column_mapping
 * @property string $status
 * @property string|null $imported_by
 */
final class FleetImportBatch extends BaseEnterpriseModel
{
    protected $table = 'fleet_import_batches';

    protected function casts(): array
    {
        return [
            'total_rows' => 'integer',
            'imported_rows' => 'integer',
            'duplicate_rows' => 'integer',
            'error_rows' => 'integer',
            'errors' => 'array',
            'column_mapping' => 'array',
        ];
    }
}
