<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\SupplierCatalog\Domain\Enums\OriginDocumentType;

/**
 * A proof of preferential origin of a supplier: an EUR.1 certificate, a REX declaration or an approved exporter authorisation,
 * with its validity, the issuing customs office, the articles it covers (none listed: every article of the supplier) and the
 * attached scan.
 *
 * @property string $supplier_id
 * @property OriginDocumentType $document_type
 * @property string $number
 * @property CarbonInterface $issue_date
 * @property CarbonInterface|null $valid_until
 * @property string|null $issuing_authority
 * @property string|null $agreement_code
 * @property string $status
 * @property string|null $file_path
 * @property string|null $file_name
 * @property string|null $file_mime
 * @property string|null $notes
 * @property CarbonInterface|null $last_alerted_at
 * @property int|null $last_alert_days
 */
final class SupplierOriginDocument extends BaseEnterpriseModel
{
    public const string Active = 'active';

    public const string Revoked = 'revoked';

    protected $table = 'supplier_origin_documents';

    protected function casts(): array
    {
        return [
            'document_type' => OriginDocumentType::class,
            'issue_date' => 'date',
            'valid_until' => 'date',
            'last_alerted_at' => 'datetime',
            'last_alert_days' => 'integer',
        ];
    }

    /**
     * @return HasMany<SupplierOriginDocumentItem, $this>
     */
    public function itemLinks(): HasMany
    {
        return $this->hasMany(SupplierOriginDocumentItem::class, 'document_id');
    }

    /**
     * valid, expiring (within 30 days), expired or revoked, on the given day.
     */
    public function validity(?CarbonInterface $on = null, int $warningDays = 30): string
    {
        $today = ($on ?? now())->copy()->startOfDay();

        return match (true) {
            $this->status === self::Revoked => 'revoked',
            $this->valid_until === null => 'valid',
            $this->valid_until->copy()->startOfDay()->lt($today) => 'expired',
            $this->valid_until->copy()->startOfDay()->lte($today->copy()->addDays($warningDays)) => 'expiring',
            default => 'valid',
        };
    }
}
