<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

/**
 * What is printed on the four storage labels of a tire set. The captions (bin, position, DOT) are texts of the API dictionary in the language of the user.
 */
final readonly class LabelData
{
    /**
     * @param  array{bin: string, position: string, dot: string, season: string}  $captions
     */
    public function __construct(
        public string $licensePlate,
        public string $depositCode,
        public ?string $binCode,
        public string $tireSize,
        public ?string $dotCode,
        public string $seasonLabel,
        public array $captions,
    ) {}
}
