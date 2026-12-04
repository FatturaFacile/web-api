<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

/**
 * Where the company stands on the two cross-border thresholds on the tax date: EUR 10,000 of intra-Community B2C distance sales and TBE services
 * (EU OSS) and CHF 100,000 of Swiss mail-order supplies. A threshold is exceeded by the current or the preceding calendar year, or by the voluntary opt-in.
 */
final readonly class ThresholdState
{
    public const string OSS_THRESHOLD_EUR = '10000.00';

    public const string MAIL_ORDER_THRESHOLD_CHF = '100000.00';

    public function __construct(
        public bool $ossExceeded = false,
        public bool $mailOrderExceeded = false,
        public string $euVolumeEur = '0.00',
        public string $chVolumeChf = '0.00',
        public bool $ossOptIn = false,
        public bool $mailOrderOptIn = false,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'oss_threshold_exceeded' => $this->ossExceeded,
            'mail_order_threshold_exceeded' => $this->mailOrderExceeded,
            'eu_b2c_volume_eur' => $this->euVolumeEur,
            'ch_mail_order_volume_chf' => $this->chVolumeChf,
            'oss_voluntary_opt_in' => $this->ossOptIn,
            'ch_mail_order_opt_in' => $this->mailOrderOptIn,
            'oss_threshold_eur' => self::OSS_THRESHOLD_EUR,
            'mail_order_threshold_chf' => self::MAIL_ORDER_THRESHOLD_CHF,
        ];
    }
}
