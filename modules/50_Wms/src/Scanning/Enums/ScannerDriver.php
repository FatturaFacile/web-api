<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Enums;

/**
 * The kind of capture hardware or software behind a scanning device.
 */
enum ScannerDriver: string
{
    case ZebraDatawedge = 'zebra_datawedge';
    case HoneywellMobility = 'honeywell_mobility';
    case DatalogicSdk = 'datalogic_sdk';
    case UhfRfidReader = 'uhf_rfid_reader';
    case MobileCamera = 'mobile_camera';
    case KeyboardWedge = 'keyboard_wedge';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * The drivers that read RFID tags in bulk instead of one symbol at a time.
     */
    public function isRfid(): bool
    {
        return $this === self::UhfRfidReader;
    }
}
