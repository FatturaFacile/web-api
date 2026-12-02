<?php

declare(strict_types=1);

namespace Modules\Quality\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A photographic or documentary evidence file attached to a non-conformity or to a CAPA action (implementation
 * evidence). The file lives on a private disk and is only served through the API.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $nonconformity_id
 * @property string|null $capa_action_id
 * @property string $kind
 * @property string $disk
 * @property string $path
 * @property string $original_name
 * @property string $mime_type
 * @property int $size_bytes
 * @property string|null $caption
 * @property string|null $uploaded_by
 */
final class QmsEvidence extends BaseEnterpriseModel
{
    public const string KindPhoto = 'photo';

    public const string KindDocument = 'document';

    /** Allowed upload extensions: images and office / PDF documents. */
    public const array Extensions = ['jpg', 'jpeg', 'png', 'webp', 'pdf', 'doc', 'docx', 'xls', 'xlsx', 'ppt', 'pptx', 'txt', 'csv'];

    public const array ImageMimeTypes = ['image/jpeg', 'image/png', 'image/webp'];

    protected $table = 'qms_evidence';

    /**
     * @return BelongsTo<QmsNonconformity, $this>
     */
    public function nonconformity(): BelongsTo
    {
        return $this->belongsTo(QmsNonconformity::class, 'nonconformity_id');
    }

    public function isImage(): bool
    {
        return in_array($this->mime_type, self::ImageMimeTypes, true);
    }
}
