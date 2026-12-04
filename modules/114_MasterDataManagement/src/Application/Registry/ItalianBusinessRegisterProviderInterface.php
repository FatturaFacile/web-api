<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Http\Client\Pool;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;

/**
 * Provider of the Italian Registro Imprese (InfoCamere / OpenAPI company data) and INI-PEC data: REA number and province, share capital, company
 * status, SDI recipient code and certified PEC, by Partita IVA, Codice Fiscale or company name. Providers are interchangeable: the strategy only
 * knows this contract, the concrete provider is bound in the service provider from configuration.
 */
interface ItalianBusinessRegisterProviderInterface
{
    public function isConfigured(): bool;

    /**
     * Queues the provider requests with `$pool->as($prefix.'<name>')`.
     */
    public function dispatch(Pool $pool, RegistryLookupQuery $query, string $prefix): void;

    /**
     * @param  array<string, mixed>  $responses  pool results keyed by name without the prefix
     * @return list<BusinessRegistryLookupResult>
     */
    public function normalize(array $responses, RegistryLookupQuery $query): array;
}
