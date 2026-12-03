<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;

/**
 * Environmental status of the customer of a document.
 */
final readonly class CustomerEnvironmentalStatus
{
    public function __construct(
        public ConaiStatus $status = ConaiStatus::StandardUtilizzatore,
        public string $plafondPercentage = '0',
        public ?string $protocolReference = null,
        public ?string $validUntil = null,
        public ?DisplayMode $displayMode = null,
    ) {}

    /** The plafond that applies on a date: zero once the declaration of the exporter has expired. */
    public function plafondOn(string $date): string
    {
        if ($this->status !== ConaiStatus::EsportatoreAbitualeMod65) {
            return '0';
        }

        if ($this->validUntil !== null && $this->validUntil < $date) {
            return '0';
        }

        return $this->plafondPercentage;
    }
}
