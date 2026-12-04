<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Illuminate\Support\Str;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Ramsey\Uuid\Uuid;

/**
 * What a domain seeder receives: the tenant to fill, the blueprint, the anchor date of the history and the deterministic helpers. The bag is shared by the
 * seeders of one build, in the order of DomainSeederCatalog, so a later domain finds the ids a previous one registered (chart of accounts, customers, items).
 */
final class DemoSeedContext
{
    private DeterministicRandom $random;

    /** @var array<string, mixed> */
    private array $bag = [];

    /**
     * @param  array<string, string>  $personaUserIds  persona code => user id (the users are created before the domains are seeded)
     */
    public function __construct(
        public readonly Tenant $tenant,
        public readonly DemoSeedBlueprint $blueprint,
        public readonly CarbonImmutable $anchorDate,
        public readonly array $personaUserIds = [],
    ) {
        $this->random = new DeterministicRandom($blueprint->code);
    }

    public function tenantId(): string
    {
        return (string) $this->tenant->getKey();
    }

    public function country(): string
    {
        return $this->blueprint->country_code;
    }

    public function isSwiss(): bool
    {
        return $this->blueprint->country_code === 'CH';
    }

    public function isItalian(): bool
    {
        return $this->blueprint->country_code === 'IT';
    }

    public function currency(): string
    {
        return (string) $this->tenant->default_currency;
    }

    /**
     * Language of the texts the domain stores: it, de or fr (the primary language of the blueprint locale).
     */
    public function language(): string
    {
        return strtolower(substr($this->blueprint->default_locale, 0, 2));
    }

    public function months(): int
    {
        return max(1, $this->blueprint->historical_months_to_generate);
    }

    /**
     * First day of the history: the first of the month, $months() months before the anchor date.
     */
    public function historyStart(): CarbonImmutable
    {
        return $this->anchorDate->startOfMonth()->subMonths($this->months());
    }

    public function random(): DeterministicRandom
    {
        return $this->random;
    }

    /**
     * Deterministic UUID of a named row of this tenant: the same name always gives the same id, another tenant another id.
     */
    public function id(string $name): string
    {
        return Uuid::uuid5($this->tenantId(), $this->blueprint->code.':'.$name)->toString();
    }

    public function put(string $key, mixed $value): void
    {
        $this->bag[$key] = $value;
    }

    public function get(string $key, mixed $default = null): mixed
    {
        return $this->bag[$key] ?? $default;
    }

    public function has(string $key): bool
    {
        return array_key_exists($key, $this->bag);
    }

    public function personaUserId(string $persona): ?string
    {
        return $this->personaUserIds[$persona] ?? null;
    }

    /**
     * Timestamps of the rows: a fixed instant derived from the anchor date, so the output does not depend on the clock.
     */
    public function now(): CarbonImmutable
    {
        return $this->anchorDate->setTime(8, 0);
    }

    public function slug(string $text): string
    {
        return Str::slug($text);
    }
}
