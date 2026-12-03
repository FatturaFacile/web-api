<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\JurisdictionOffice;
use Modules\IntellectualProperty\Domain\Enums\OppositionStatus;
use Modules\IntellectualProperty\Domain\Enums\TrademarkMarkType;

/**
 * @property string $ip_family_id
 * @property JurisdictionOffice $jurisdiction_office
 * @property string $country_code
 * @property string $application_number
 * @property CarbonInterface $filing_date
 * @property string|null $publication_number
 * @property CarbonInterface|null $publication_date
 * @property string|null $registration_grant_number
 * @property CarbonInterface|null $registration_grant_date
 * @property CarbonInterface|null $expiration_date
 * @property CarbonInterface|null $priority_deadline_12m_6m
 * @property CarbonInterface|null $pct_national_phase_deadline_30m_31m
 * @property list<int>|null $nice_class_numbers
 * @property TrademarkMarkType|null $trademark_mark_type
 * @property bool $watch_service_active
 * @property CarbonInterface|null $opposition_deadline
 * @property OppositionStatus $opposition_status
 * @property string|null $patent_attorney_contact_id
 * @property string|null $intangible_asset_id
 * @property IpStatus $status
 * @property string|null $notes
 */
final class IpNationalFiling extends BaseEnterpriseModel
{
    protected $table = 'ip_national_filings';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'jurisdiction_office' => JurisdictionOffice::class,
            'status' => IpStatus::class,
            'opposition_status' => OppositionStatus::class,
            'trademark_mark_type' => TrademarkMarkType::class,
            'filing_date' => 'date:Y-m-d',
            'publication_date' => 'date:Y-m-d',
            'registration_grant_date' => 'date:Y-m-d',
            'expiration_date' => 'date:Y-m-d',
            'priority_deadline_12m_6m' => 'date:Y-m-d',
            'pct_national_phase_deadline_30m_31m' => 'date:Y-m-d',
            'opposition_deadline' => 'date:Y-m-d',
            'nice_class_numbers' => 'array',
            'watch_service_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<IpFamily, $this> */
    public function family(): BelongsTo
    {
        return $this->belongsTo(IpFamily::class, 'ip_family_id');
    }

    /** @return HasMany<IpAnnuitySchedule, $this> */
    public function schedules(): HasMany
    {
        return $this->hasMany(IpAnnuitySchedule::class, 'ip_national_filing_id');
    }
}
