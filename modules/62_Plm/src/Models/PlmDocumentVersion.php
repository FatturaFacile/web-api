<?php

declare(strict_types=1);

namespace Modules\Plm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One immutable file of a technical document, with its SHA-256 checksum.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $document_id
 * @property int $version
 * @property string $file_name
 * @property string $extension
 * @property string|null $mime_type
 * @property int $size_bytes
 * @property string $checksum_sha256
 * @property string $storage_disk
 * @property string $storage_path
 * @property string|null $change_note
 * @property string|null $uploaded_by
 */
final class PlmDocumentVersion extends BaseEnterpriseModel
{
    protected $table = 'plm_document_versions';

    protected function casts(): array
    {
        return [
            'version' => 'integer',
            'size_bytes' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<PlmDocument, $this>
     */
    public function document(): BelongsTo
    {
        return $this->belongsTo(PlmDocument::class, 'document_id');
    }
}
