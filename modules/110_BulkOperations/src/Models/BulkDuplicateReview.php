<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * An import row that matches an existing record and was parked by the `flag_for_review` strategy until a user decides.
 *
 * @property string $bulk_operation_id
 * @property string $entity_type
 * @property int $row_number
 * @property string|null $matched_record_id
 * @property string $match_key
 * @property array<string, mixed> $payload
 * @property string $status
 * @property CarbonInterface|null $resolved_at
 * @property string|null $resolved_by
 */
final class BulkDuplicateReview extends BaseEnterpriseModel
{
    public const string PENDING = 'pending';

    public const string MERGED = 'merged';

    public const string KEPT = 'kept';

    public const string DISMISSED = 'dismissed';

    protected $table = 'bulk_duplicate_reviews';

    protected function casts(): array
    {
        return ['row_number' => 'integer', 'payload' => 'array', 'resolved_at' => 'datetime'];
    }
}
