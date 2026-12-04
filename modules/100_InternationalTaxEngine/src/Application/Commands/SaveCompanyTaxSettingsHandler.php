<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Models\CompanyTaxSetting;

final readonly class SaveCompanyTaxSettingsHandler
{
    private const array FIELDS = [
        'fiscal_country', 'vies_active', 'vat_identification_number', 'oss_voluntary_opt_in', 'ioss_registered', 'ioss_number', 'ch_mail_order_opt_in', 'ch_mail_order_registered_at',
    ];

    public function __construct(private ThresholdTracker $thresholds) {}

    public function handle(SaveCompanyTaxSettingsCommand $command): CompanyTaxSetting
    {
        $settings = $this->thresholds->settings();
        $values = array_intersect_key($command->values, array_flip(self::FIELDS));

        if (isset($values['fiscal_country'])) {
            $values['fiscal_country'] = strtoupper((string) $values['fiscal_country']);
        }

        $settings->forceFill($values)->save();
        $this->thresholds->refresh(CarbonImmutable::today());

        return $settings->refresh();
    }
}
