<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Http\Client\Pool;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;

/**
 * One official registry (or family of registries) the master data can be certified against. The lookup handler asks every applicable strategy to
 * queue its HTTP requests in a single `Http::pool`, so all registries are queried in parallel, then hands each strategy its own responses.
 */
interface OfficialBusinessRegistryStrategyInterface
{
    /**
     * Stable identifier: prefix of the pool keys, key of the circuit breaker and of the warnings.
     */
    public function key(): string;

    public function supports(RegistryLookupQuery $query): bool;

    /**
     * Queues the requests of this strategy with `$pool->as($this->key().':<name>')`.
     */
    public function dispatch(Pool $pool, RegistryLookupQuery $query): void;

    /**
     * @param  array<string, mixed>  $responses  the pool results of this strategy keyed by the name after the prefix (a Response or the exception of a failed call)
     * @return list<BusinessRegistryLookupResult>
     */
    public function normalize(array $responses, RegistryLookupQuery $query): array;
}
