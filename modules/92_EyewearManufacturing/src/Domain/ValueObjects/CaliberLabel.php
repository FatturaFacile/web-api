<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\ValueObjects;

use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;

/**
 * Eye size, bridge and temple length of a frame, printed as 52□18-145 (lens width 52 mm, bridge 18 mm, temple 145 mm).
 */
final readonly class CaliberLabel
{
    public function __construct(public int $lensWidth, public int $bridge, public int $templeLength)
    {
        if ($lensWidth < 20 || $lensWidth > 80 || $bridge < 8 || $bridge > 30 || $templeLength < 90 || $templeLength > 180) {
            throw EyewearException::because('caliber_out_of_range', ['label' => $this->raw()]);
        }
    }

    /**
     * Parses 52□18-145 and its keyboard variants (52 18 145, 52x18-145, 52-18-145).
     *
     * @throws EyewearException caliber_invalid, caliber_out_of_range
     */
    public static function parse(string $text): self
    {
        if (preg_match('/^\s*(\d{2,3})\s*(?:\x{25A1}|\[\]|x|X|-|\s)\s*(\d{1,2})\s*[-\s]\s*(\d{2,3})\s*$/u', $text, $match) !== 1) {
            throw EyewearException::because('caliber_invalid', ['label' => $text]);
        }

        return new self((int) $match[1], (int) $match[2], (int) $match[3]);
    }

    public function label(): string
    {
        return $this->lensWidth.'□'.$this->bridge.'-'.$this->templeLength;
    }

    /** The label with the digits only, used inside SKUs: 52-18-145. */
    public function slug(): string
    {
        return $this->lensWidth.'-'.$this->bridge.'-'.$this->templeLength;
    }

    private function raw(): string
    {
        return $this->lensWidth.'/'.$this->bridge.'/'.$this->templeLength;
    }
}
