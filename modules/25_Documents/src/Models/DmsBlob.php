<?php

declare(strict_types=1);

namespace Modules\Documents\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * One physical file of the vault, addressed by the SHA-256 of its content (deduplication per tenant). `ref_count` is the
 * number of document versions pointing at it; the file leaves the disk only when it drops to zero.
 *
 * @property string $sha256
 * @property string $disk
 * @property string $path
 * @property int $size
 * @property int $stored_size
 * @property bool $is_encrypted
 * @property int $ref_count
 */
final class DmsBlob extends BaseEnterpriseModel
{
    protected $table = 'dms_blobs';

    protected function casts(): array
    {
        return [
            'size' => 'integer',
            'stored_size' => 'integer',
            'ref_count' => 'integer',
            'is_encrypted' => 'boolean',
        ];
    }
}
