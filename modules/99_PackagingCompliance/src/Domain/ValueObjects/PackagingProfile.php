<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;

/**
 * The multi level packaging profile of a product (at most one spec per level).
 */
final readonly class PackagingProfile
{
    /** @var array<string, PackagingLevelSpec> */
    private array $byLevel;

    /**
     * @param  list<PackagingLevelSpec>  $specs
     */
    public function __construct(array $specs)
    {
        $indexed = [];

        foreach ($specs as $spec) {
            $indexed[$spec->level->value] = $spec;
        }

        $this->byLevel = $indexed;
    }

    public function isEmpty(): bool
    {
        return $this->byLevel === [];
    }

    public function level(PackagingLevel $level): ?PackagingLevelSpec
    {
        return $this->byLevel[$level->value] ?? null;
    }

    /**
     * The specs from the primary to the tertiary level.
     *
     * @return list<PackagingLevelSpec>
     */
    public function ordered(): array
    {
        $ordered = [];

        foreach (PackagingLevel::cases() as $level) {
            if (isset($this->byLevel[$level->value])) {
                $ordered[] = $this->byLevel[$level->value];
            }
        }

        return $ordered;
    }
}
