<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Enums;

use Modules\PrintDesigner\Domain\Enums\Concerns\HasValues;

/**
 * Regulatory areas of a page that the designer locks.
 */
enum ZoneType: string
{
    use HasValues;

    case SWISS_QR_BILL = 'swiss_qr_bill_bottom_105mm';
    case ITALIAN_COURTESY_FOOTER = 'italian_fattura_pa_courtesy_footer';

    /** Height of the Swiss payment part (SIX Implementation Guidelines QR-bill). */
    public const float QR_BILL_HEIGHT_MM = 105.0;

    public const float QR_BILL_WIDTH_MM = 210.0;

    public const float COURTESY_FOOTER_HEIGHT_MM = 20.0;

    /**
     * @return array{width: float, height: float, anchor: string}
     */
    public function lockedDimensionsMm(): array
    {
        return match ($this) {
            self::SWISS_QR_BILL => ['width' => self::QR_BILL_WIDTH_MM, 'height' => self::QR_BILL_HEIGHT_MM, 'anchor' => 'bottom_last_page'],
            self::ITALIAN_COURTESY_FOOTER => ['width' => 210.0, 'height' => self::COURTESY_FOOTER_HEIGHT_MM, 'anchor' => 'bottom_every_page'],
        };
    }

    /** Fonts the zone accepts. */
    public function defaultFont(): string
    {
        return 'Liberation Sans';
    }
}
