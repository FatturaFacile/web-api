<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * State of one record before an operation touched it: `created` rows remove the record on rollback, `updated` rows restore the
 * changed columns kept in `before`, `deleted` rows bring the record back.
 *
 * @property string $bulk_operation_id
 * @property string $entity_type
 * @property string $record_id
 * @property string $action
 * @property array<string, mixed>|null $before
 * @property array<string, mixed>|null $after
 */
final class BulkOperationSnapshot extends Model
{
    use BelongsToTenant, HasUuids;

    public const string CREATED = 'created';

    public const string UPDATED = 'updated';

    public const string DELETED = 'deleted';

    protected $table = 'bulk_operation_snapshots';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return ['before' => 'array', 'after' => 'array'];
    }

    /**
     * @return BelongsTo<BulkOperation, $this>
     */
    public function operation(): BelongsTo
    {
        return $this->belongsTo(BulkOperation::class, 'bulk_operation_id');
    }
}
