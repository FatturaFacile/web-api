<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CertifiedMailNlpGateway\Domain\Enums\AttachmentKind;

/**
 * A file of a certified message with its SHA-256 and the text extracted from it (PDF, plain text, XML).
 *
 * @property string $certified_message_id
 * @property string $file_name
 * @property string|null $mime_type
 * @property int $size_bytes
 * @property string $sha256
 * @property string $storage_path
 * @property string|null $extracted_text
 * @property AttachmentKind $kind
 */
final class CertifiedMessageAttachment extends BaseEnterpriseModel
{
    protected $table = 'certified_message_attachments';

    protected function casts(): array
    {
        return ['kind' => AttachmentKind::class, 'size_bytes' => 'integer'];
    }

    /** @return BelongsTo<CertifiedMessage, $this> */
    public function message(): BelongsTo
    {
        return $this->belongsTo(CertifiedMessage::class, 'certified_message_id');
    }
}
