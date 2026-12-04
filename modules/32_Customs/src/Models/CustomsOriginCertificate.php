<?php

declare(strict_types=1);

namespace Modules\Customs\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Customs\Enums\OriginCertificateStatus;

/**
 * A preferential origin certificate (EUR.1, EUR-MED or A.TR) issued for a shipment: the parties, the issuing authority, the validity
 * and the goods lines with their tariff code and origin criterion.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $certificate_type
 * @property string $certificate_number
 * @property string $status
 * @property string|null $invoice_id
 * @property string|null $declaration_id
 * @property string|null $free_trade_agreement_id
 * @property string|null $agreement_code
 * @property string $exporter_name
 * @property string|null $exporter_address
 * @property string $exporter_country
 * @property string|null $exporter_identifier
 * @property string $consignee_name
 * @property string|null $consignee_address
 * @property string $consignee_country
 * @property string $origin_country
 * @property string $destination_country
 * @property string|null $transport_details
 * @property string|null $remarks
 * @property string|null $invoice_number
 * @property Carbon|null $invoice_date
 * @property string|null $currency
 * @property string $issuing_authority
 * @property string|null $issuing_place
 * @property Carbon $issued_on
 * @property Carbon $valid_from
 * @property Carbon $valid_until
 * @property array<string, mixed>|null $evaluation
 * @property Carbon|null $cancelled_at
 * @property string|null $cancellation_reason
 * @property string|null $replaces_id
 * @property string|null $replaced_by_id
 * @property string|null $created_by
 */
final class CustomsOriginCertificate extends CustomsRecord
{
    protected $table = 'customs_origin_certificates';

    protected function casts(): array
    {
        return [
            'invoice_date' => 'date',
            'issued_on' => 'date',
            'valid_from' => 'date',
            'valid_until' => 'date',
            'evaluation' => 'array',
            'cancelled_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<CustomsOriginCertificateLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(CustomsOriginCertificateLine::class, 'certificate_id')->orderBy('line_number');
    }

    /**
     * @return BelongsTo<CustomsDeclaration, $this>
     */
    public function declaration(): BelongsTo
    {
        return $this->belongsTo(CustomsDeclaration::class, 'declaration_id');
    }

    public function isIssued(): bool
    {
        return $this->status === OriginCertificateStatus::Issued->value;
    }

    /**
     * Past its validity: a certificate presented after `valid_until` is no longer accepted.
     */
    public function isExpired(): bool
    {
        return $this->isIssued() && $this->valid_until->endOfDay()->isPast();
    }
}
