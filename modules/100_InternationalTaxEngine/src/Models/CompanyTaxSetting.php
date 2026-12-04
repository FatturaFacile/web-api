<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Cross-border settings of a company: fiscal country, VIES / UID status, the voluntary EU OSS and Swiss mail-order elections and the year-to-date
 * threshold snapshots.
 *
 * @property string $fiscal_country
 * @property bool $vies_active
 * @property string|null $vat_identification_number
 * @property bool $oss_voluntary_opt_in
 * @property bool $ioss_registered
 * @property string|null $ioss_number
 * @property bool $ch_mail_order_opt_in
 * @property Carbon|null $ch_mail_order_registered_at
 * @property string $eu_b2c_volume_eur_ytd
 * @property string $ch_mail_order_volume_chf_ytd
 * @property int|null $volume_year
 */
final class CompanyTaxSetting extends BaseEnterpriseModel
{
    protected $table = 'tax_engine_company_settings';

    protected function casts(): array
    {
        return [
            'vies_active' => 'boolean',
            'oss_voluntary_opt_in' => 'boolean',
            'ioss_registered' => 'boolean',
            'ch_mail_order_opt_in' => 'boolean',
            'ch_mail_order_registered_at' => 'date',
            'eu_b2c_volume_eur_ytd' => 'decimal:2',
            'ch_mail_order_volume_chf_ytd' => 'decimal:2',
            'volume_year' => 'integer',
        ];
    }
}
