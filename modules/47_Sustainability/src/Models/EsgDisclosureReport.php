<?php

declare(strict_types=1);

namespace Modules\Sustainability\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A generated sustainability disclosure (PDF, XBRL or JSON audit package) of a reporting period with the SHA-256 of the
 * stored file and the payload it was rendered from, so the filing can be verified and reproduced later.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $reporting_period_id
 * @property string $standard
 * @property string $format
 * @property string $locale
 * @property string $disk
 * @property string $file_path
 * @property string $file_name
 * @property int $size_bytes
 * @property string $checksum_sha256
 * @property string|null $generated_by
 * @property Carbon $generated_at
 * @property array<string, mixed>|null $payload_snapshot
 */
final class EsgDisclosureReport extends BaseEnterpriseModel
{
    public const string FormatPdf = 'PDF';

    public const string FormatXbrl = 'XBRL';

    public const string FormatJsonAudit = 'JSON_AUDIT';

    /** @var list<string> */
    public const array Formats = [self::FormatPdf, self::FormatXbrl, self::FormatJsonAudit];

    protected $table = 'esg_disclosure_reports';

    protected function casts(): array
    {
        return [
            'size_bytes' => 'integer',
            'generated_at' => 'datetime',
            'payload_snapshot' => 'array',
        ];
    }
}
