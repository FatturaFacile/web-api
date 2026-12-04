<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Handlers;

use Illuminate\Http\Client\Pool;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Log;
use Modules\MasterDataManagement\Application\Queries\LookupCompanyInOfficialRegistriesQuery;
use Modules\MasterDataManagement\Application\Queries\RegistryLookupOutcome;
use Modules\MasterDataManagement\Application\Registry\OfficialBusinessRegistryStrategyInterface;
use Modules\MasterDataManagement\Application\Registry\RegistryCircuitBreaker;
use Modules\MasterDataManagement\Application\Registry\RegistryResponses;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;
use Throwable;

/**
 * Classifies the search text, asks every applicable registry strategy to queue its requests in ONE `Http::pool` (the registries are queried in
 * parallel), merges the answers about the same company and ranks them. Unreachable registries degrade to a warning (circuit breaker, no exception) and a
 * complete answer is cached, so typing the same key again costs no registry call.
 */
final class LookupCompanyInOfficialRegistriesHandler
{
    /**
     * @param  iterable<OfficialBusinessRegistryStrategyInterface>  $strategies
     */
    public function __construct(
        private readonly iterable $strategies,
        private readonly RegistryCircuitBreaker $breaker,
    ) {}

    public function handle(LookupCompanyInOfficialRegistriesQuery $query): RegistryLookupOutcome
    {
        $limit = max(1, min((int) config('mdm.registry.max_results', 10), $query->limit));
        $lookup = RegistryLookupQuery::detect($query->term, $query->scope, $query->country, $query->canton, $limit);

        $cacheKey = 'mdm:lookup:'.$lookup->cacheKey();
        $cached = Cache::get($cacheKey);
        if ($cached instanceof RegistryLookupOutcome) {
            return $cached->asCached();
        }

        $warnings = [];
        $active = [];
        foreach ($this->strategies as $strategy) {
            if (! $strategy->supports($lookup)) {
                continue;
            }

            if ($this->breaker->isOpen($strategy->key())) {
                $warnings[] = ['registry' => $strategy->key(), 'reason' => 'circuit_open'];

                continue;
            }

            $active[] = $strategy;
        }

        if ($active === []) {
            return new RegistryLookupOutcome($lookup->type, $lookup->normalized, [], $warnings);
        }

        try {
            $responses = Http::pool(function (Pool $pool) use ($active, $lookup): void {
                foreach ($active as $strategy) {
                    $strategy->dispatch($pool, $lookup);
                }
            });
        } catch (Throwable $exception) {
            Log::warning('MDM registry pool failed', ['error' => $exception->getMessage()]);
            $responses = [];
        }

        $found = [];
        foreach ($active as $strategy) {
            $own = $this->responsesOf($strategy->key(), (array) $responses);

            if ($own === [] || $this->allFailed($own)) {
                $this->breaker->recordFailure($strategy->key());
                $warnings[] = ['registry' => $strategy->key(), 'reason' => 'unavailable'];

                continue;
            }

            $this->breaker->recordSuccess($strategy->key());

            try {
                array_push($found, ...$strategy->normalize($own, $lookup));
            } catch (Throwable $exception) {
                Log::warning('MDM registry answer could not be read', ['registry' => $strategy->key(), 'error' => $exception->getMessage()]);
                $warnings[] = ['registry' => $strategy->key(), 'reason' => 'unavailable'];
            }
        }

        $outcome = new RegistryLookupOutcome($lookup->type, $lookup->normalized, $this->rank($found, $limit), $warnings);

        if ($warnings === []) {
            Cache::put($cacheKey, $outcome, (int) config('mdm.registry.cache_ttl', 21600));
        }

        return $outcome;
    }

    /**
     * @param  array<string, mixed>  $responses
     * @return array<string, mixed>
     */
    private function responsesOf(string $key, array $responses): array
    {
        $own = [];
        foreach ($responses as $name => $response) {
            if (str_starts_with((string) $name, $key.':')) {
                $own[substr((string) $name, strlen($key) + 1)] = $response;
            }
        }

        return $own;
    }

    /**
     * @param  array<string, mixed>  $responses
     */
    private function allFailed(array $responses): bool
    {
        foreach ($responses as $response) {
            if (! RegistryResponses::failed($response)) {
                return false;
            }
        }

        return true;
    }

    /**
     * Collapses the answers about the same company (same UID / VAT / tax code) into one, then sorts by relevance and legal name.
     *
     * @param  list<BusinessRegistryLookupResult>  $found
     * @return list<BusinessRegistryLookupResult>
     */
    private function rank(array $found, int $limit): array
    {
        $merged = [];
        foreach ($found as $result) {
            $key = $this->mergeKey($result, $merged);
            $merged[$key] = isset($merged[$key]) ? $merged[$key]->enrichedWith($result) : $result;
        }

        $results = array_values($merged);
        usort($results, static fn (BusinessRegistryLookupResult $a, BusinessRegistryLookupResult $b): int => [$b->relevance, $a->legalName] <=> [$a->relevance, $b->legalName]);

        return array_slice($results, 0, $limit);
    }

    /**
     * An answer carrying only the VIES form of an Italian VAT number and one carrying the plain Partita IVA are the same company.
     *
     * @param  array<string, BusinessRegistryLookupResult>  $merged
     */
    private function mergeKey(BusinessRegistryLookupResult $result, array $merged): string
    {
        $key = $result->identityKey();
        if (isset($merged[$key]) || $result->italianVatNumber === null) {
            return $key;
        }

        foreach ($merged as $existingKey => $existing) {
            if ($existing->italianVatNumber === $result->italianVatNumber || $existing->euVatNumber === 'IT'.$result->italianVatNumber) {
                return $existingKey;
            }
        }

        return $key;
    }
}
