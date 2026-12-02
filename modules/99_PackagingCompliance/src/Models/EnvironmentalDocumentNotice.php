<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The legal notice text the packaging module added to a document.
 *
 * @property string $document_type
 * @property string $document_id
 * @property string $notice_text
 */
final class EnvironmentalDocumentNotice extends BaseEnterpriseModel
{
    protected $table = 'environmental_document_notices';
}
