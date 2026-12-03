<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\ValueObjects;

use InvalidArgumentException;

/**
 * Semantic Version 2.0.0 (major.minor.patch with optional pre-release; build metadata is accepted and ignored by the precedence).
 */
final readonly class SemVer
{
    private const string PATTERN = '/^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-((?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*)(?:\.(?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*))*))?(?:\+([0-9a-zA-Z-]+(?:\.[0-9a-zA-Z-]+)*))?$/';

    /**
     * @param  list<string>  $preRelease
     */
    private function __construct(
        public int $major,
        public int $minor,
        public int $patch,
        public array $preRelease,
        public string $original,
    ) {}

    public static function isValid(string $version): bool
    {
        return preg_match(self::PATTERN, $version) === 1;
    }

    public static function parse(string $version): self
    {
        if (preg_match(self::PATTERN, $version, $matches) !== 1) {
            throw new InvalidArgumentException('Not a semantic version: '.$version);
        }

        $preRelease = isset($matches[4]) && $matches[4] !== '' ? explode('.', $matches[4]) : [];

        return new self((int) $matches[1], (int) $matches[2], (int) $matches[3], $preRelease, $version);
    }

    public function isPreRelease(): bool
    {
        return $this->preRelease !== [];
    }

    /**
     * Precedence of SemVer 2.0.0 section 11: -1, 0 or 1.
     */
    public function compare(self $other): int
    {
        foreach ([[$this->major, $other->major], [$this->minor, $other->minor], [$this->patch, $other->patch]] as [$left, $right]) {
            if ($left !== $right) {
                return $left <=> $right;
            }
        }

        if ($this->preRelease === [] && $other->preRelease === []) {
            return 0;
        }

        if ($this->preRelease === []) {
            return 1;
        }

        if ($other->preRelease === []) {
            return -1;
        }

        foreach ($this->preRelease as $index => $identifier) {
            if (! isset($other->preRelease[$index])) {
                return 1;
            }

            $against = $other->preRelease[$index];
            $bothNumeric = ctype_digit($identifier) && ctype_digit($against);

            if ($identifier === $against) {
                continue;
            }

            if ($bothNumeric) {
                return (int) $identifier <=> (int) $against;
            }

            if (ctype_digit($identifier) !== ctype_digit($against)) {
                return ctype_digit($identifier) ? -1 : 1;
            }

            return strcmp($identifier, $against) <=> 0;
        }

        return count($this->preRelease) <=> count($other->preRelease);
    }

    public function isGreaterThan(self $other): bool
    {
        return $this->compare($other) > 0;
    }

    public function __toString(): string
    {
        return $this->original;
    }
}
