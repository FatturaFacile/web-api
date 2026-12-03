<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Enums;

use Modules\PrintDesigner\Domain\Enums\Concerns\HasValues;

/**
 * Output of the render engine.
 */
enum OutputFormat: string
{
    use HasValues;

    case PDF = 'pdf';
    case ZPL = 'zpl';
    case ESCPOS = 'escpos';

    public function mimeType(): string
    {
        return match ($this) {
            self::PDF => 'application/pdf',
            self::ZPL => 'application/x-zpl',
            self::ESCPOS => 'application/octet-stream',
        };
    }

    public function extension(): string
    {
        return $this->value === 'escpos' ? 'bin' : $this->value;
    }

    /** Binary outputs travel base64 encoded, the ZPL program travels as text. */
    public function isBinary(): bool
    {
        return $this !== self::ZPL;
    }
}
