<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\DangerousGoods\Domain\Enums\SdsStatus;

/**
 * Revision of the safety data sheet of a product in one language: the PDF file with its SHA-256 fingerprint and the regulatory flags (REACH, OPChim, eSDS).
 *
 * @property string $product_id
 * @property string $version_number
 * @property CarbonInterface $revision_date
 * @property CarbonInterface|null $effective_date
 * @property string $language
 * @property string $disk
 * @property string $file_path
 * @property string $file_name
 * @property string $file_hash_sha256
 * @property bool $reach_compliant
 * @property bool $opchim_compliant
 * @property bool $is_extended_sds
 * @property string|null $change_summary
 * @property SdsStatus $status
 * @property string|null $published_by_user_id
 * @property CarbonInterface|null $published_at
 */
final class SdsDocumentRevision extends BaseEnterpriseModel
{
    protected $table = 'sds_document_revisions';

    protected function casts(): array
    {
        return [
            'revision_date' => 'date',
            'effective_date' => 'date',
            'reach_compliant' => 'boolean',
            'opchim_compliant' => 'boolean',
            'is_extended_sds' => 'boolean',
            'status' => SdsStatus::class,
            'published_at' => 'datetime',
        ];
    }
}
