<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

/**
 * Ordinary working week of a contract: the ISO weekdays (1 = Monday) and the daily window, in the time zone of the contract.
 */
final readonly class BusinessWindow
{
    /**
     * @param  list<int>  $days  ISO weekdays that are working days
     * @param  string  $start  HH:MM, inclusive
     * @param  string  $end  HH:MM, exclusive
     */
    public function __construct(
        public array $days = [1, 2, 3, 4, 5],
        public string $start = '09:00',
        public string $end = '18:00',
        public string $timezone = 'Europe/Rome',
    ) {}

    /**
     * @param  array<string, mixed>|null  $raw
     */
    public static function fromArray(?array $raw, string $timezone = 'Europe/Rome'): self
    {
        $raw ??= [];
        $days = array_values(array_filter(array_map('intval', (array) ($raw['days'] ?? [1, 2, 3, 4, 5])), static fn (int $day): bool => $day >= 1 && $day <= 7));

        return new self($days === [] ? [1, 2, 3, 4, 5] : $days, (string) ($raw['start'] ?? '09:00'), (string) ($raw['end'] ?? '18:00'), $timezone);
    }

    /**
     * @return array{days: list<int>, start: string, end: string}
     */
    public function toArray(): array
    {
        return ['days' => $this->days, 'start' => $this->start, 'end' => $this->end];
    }
}
