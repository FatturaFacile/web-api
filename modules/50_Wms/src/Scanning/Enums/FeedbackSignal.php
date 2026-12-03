<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Enums;

/**
 * What the terminal shows and plays after a scan: green, amber or red, with the matching vibration and tone.
 */
enum FeedbackSignal: string
{
    case Success = 'success';
    case Warning = 'warning';
    case Error = 'error';

    /**
     * Vibration pattern in milliseconds (vibrate, pause, vibrate...).
     *
     * @return list<int>
     */
    public function hapticPattern(): array
    {
        return match ($this) {
            self::Success => [80],
            self::Warning => [150, 80, 150],
            self::Error => [400, 120, 400, 120, 400],
        };
    }

    /**
     * Name of the tone: a short high chime, a double beep or a long low buzz.
     */
    public function audioCue(): string
    {
        return match ($this) {
            self::Success => 'chime_high',
            self::Warning => 'beep_double',
            self::Error => 'buzz_low',
        };
    }
}
