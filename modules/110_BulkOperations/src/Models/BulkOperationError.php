<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * A row an import rejected: its number in the file, the raw cells and every failing column with its error code.
 *
 * @property string $bulk_operation_id
 * @property int $row_number
 * @property array<string, string|null>|null $raw_values
 * @property list<array{column: string|null, field: string|null, code: string, severity: string, params?: array<string, mixed>}> $issues
 */
final class BulkOperationError extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'bulk_operation_errors';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return ['row_number' => 'integer', 'raw_values' => 'array', 'issues' => 'array'];
    }
}
