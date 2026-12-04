<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Http\Client\Pool;
use Modules\MasterDataManagement\Domain\Enums\LegalForm;
use Modules\MasterDataManagement\Domain\Enums\RegistryQueryType;
use Modules\MasterDataManagement\Domain\Enums\RegistryScope;
use Modules\MasterDataManagement\Domain\Enums\RegistrySource;
use Modules\MasterDataManagement\Domain\Enums\VatActiveStatus;
use Modules\MasterDataManagement\Domain\Validators\ItalianVatValidator;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;
use Modules\MasterDataManagement\Domain\ValueObjects\RegisteredAddress;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;

/**
 * Italy and the European Union: the EU VIES service validates any intra-community VAT number (and returns the registered name and address), the
 * Registro Imprese / INI-PEC provider adds REA, share capital, company status, SDI recipient code and certified PEC for Italian companies and is the
 * only way to search by company name or Codice Fiscale. VIES and the provider requests share the same pool.
 */
final class ItRegistroImpreseViesSdiLookupStrategy implements OfficialBusinessRegistryStrategyInterface
{
    public function __construct(private readonly ItalianBusinessRegisterProviderInterface $provider) {}

    public function key(): string
    {
        return 'it';
    }

    public function supports(RegistryLookupQuery $query): bool
    {
        if ($query->scope === RegistryScope::Switzerland || $query->type === RegistryQueryType::SwissUid) {
            return false;
        }

        return match ($query->type) {
            RegistryQueryType::Vat => $this->viesSupports($query) || ($query->country === 'IT' && $this->provider->isConfigured()),
            RegistryQueryType::TaxCode => $query->scope !== RegistryScope::EuVies && $this->provider->isConfigured(),
            RegistryQueryType::CompanyName => $query->scope !== RegistryScope::EuVies && $this->provider->isConfigured() && ($query->country === null || $query->country === 'IT'),
            default => false,
        };
    }

    public function dispatch(Pool $pool, RegistryLookupQuery $query): void
    {
        if ($this->viesSupports($query)) {
            $vies = (array) config('services.vies');
            [$country, $number] = $this->splitVat($query->normalized);

            $request = $pool->as($this->key().':vies')->timeout((int) ($vies['timeout'] ?? 8))->acceptJson();
            $request->get(rtrim((string) $vies['base_url'], '/')."/ms/{$country}/vat/{$number}");
        }

        if ($this->providerApplies($query)) {
            $this->provider->dispatch($pool, $query, $this->key().':');
        }
    }

    public function normalize(array $responses, RegistryLookupQuery $query): array
    {
        $results = [];

        if ($this->providerApplies($query)) {
            $providerResponses = [];
            foreach ($responses as $name => $response) {
                $providerResponses[(string) $name] = $response;
            }
            $results = $this->provider->normalize($providerResponses, $query);
        }

        $vies = $this->fromVies($responses['vies'] ?? null, $query);
        if ($vies !== null) {
            $results[] = $vies;
        }

        return $results;
    }

    private function viesSupports(RegistryLookupQuery $query): bool
    {
        return $query->type === RegistryQueryType::Vat && $query->scope !== RegistryScope::Switzerland && $this->splitVat($query->normalized)[0] !== '';
    }

    private function providerApplies(RegistryLookupQuery $query): bool
    {
        if (! $this->provider->isConfigured()) {
            return false;
        }

        return $query->type !== RegistryQueryType::Vat || $query->country === 'IT';
    }

    /**
     * @return array{0: string, 1: string} VIES member state code (Greece is EL) and the number without the prefix
     */
    private function splitVat(string $vat): array
    {
        if (preg_match('/^([A-Z]{2})([A-Z0-9+*]+)$/', $vat, $match) !== 1) {
            return ['', ''];
        }

        return [$match[1], $match[2]];
    }

    private function fromVies(mixed $response, RegistryLookupQuery $query): ?BusinessRegistryLookupResult
    {
        $body = RegistryResponses::json($response);
        if ($body === null || ($body['isValid'] ?? $body['valid'] ?? false) !== true) {
            return null;
        }

        [$country, $number] = $this->splitVat($query->normalized);
        $name = RegistryResponses::text($body['name'] ?? null);
        $name = $name === '---' ? null : $name;
        $isItaly = $country === 'IT';

        return new BusinessRegistryLookupResult(
            registrySource: $isItaly ? RegistrySource::ItalianBusinessRegisterCciaa : RegistrySource::EuViesVat,
            legalName: $name ?? '',
            italianVatNumber: $isItaly && ItalianVatValidator::isValid($number) ? $number : null,
            legalForm: LegalForm::fromText($name),
            vatActiveStatus: VatActiveStatus::Active,
            registeredAddress: $this->parseAddress(RegistryResponses::text($body['address'] ?? null), $country),
            relevance: 1.0,
            euVatNumber: $country.$number,
        );
    }

    /**
     * VIES answers "VIA ROMA 1\n20100 MILANO MI" (Italy) or a free multi-line address of the member state: the last line carries postal code and city.
     */
    private function parseAddress(?string $raw, string $country): RegisteredAddress
    {
        $lines = array_values(array_filter(array_map('trim', preg_split('/\R/', (string) $raw) ?: []), static fn (string $line): bool => $line !== '' && $line !== '---'));
        if ($lines === []) {
            return new RegisteredAddress(countryIso: $country === 'EL' ? 'GR' : $country);
        }

        $postal = $city = $region = null;
        $last = $lines[count($lines) - 1];
        if (count($lines) > 1 && preg_match('/^(\d{4,5})\s+(.+?)(?:\s+([A-Z]{2}))?$/u', $last, $match) === 1) {
            [$postal, $city, $region] = [$match[1], $match[2], $match[3] ?? null];
            array_pop($lines);
        }

        return new RegisteredAddress(implode(' ', $lines), null, $postal, $city, $country === 'IT' ? $region : null, $country === 'EL' ? 'GR' : $country);
    }
}
