<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Http\Client\Pool;
use Modules\MasterDataManagement\Domain\Enums\LegalForm;
use Modules\MasterDataManagement\Domain\Enums\RegistryQueryType;
use Modules\MasterDataManagement\Domain\Enums\RegistrySource;
use Modules\MasterDataManagement\Domain\Enums\VatActiveStatus;
use Modules\MasterDataManagement\Domain\Services\NameNormalizer;
use Modules\MasterDataManagement\Domain\Services\TrigramSimilarity;
use Modules\MasterDataManagement\Domain\Validators\ItalianFiscalCodeValidator;
use Modules\MasterDataManagement\Domain\Validators\ItalianVatValidator;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;
use Modules\MasterDataManagement\Domain\ValueObjects\RegisteredAddress;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;

/**
 * Registro Imprese (InfoCamere) and INI-PEC through the OpenAPI company-data REST service (bearer token, `services.registro_imprese`). The
 * company record, the SDI recipient code and the certified PEC are three calls queued in the same pool; a missing SDI or PEC answer only
 * leaves those fields empty.
 */
final class OpenApiItalianBusinessRegisterProvider implements ItalianBusinessRegisterProviderInterface
{
    public function isConfigured(): bool
    {
        return filled(config('services.registro_imprese.token'));
    }

    public function dispatch(Pool $pool, RegistryLookupQuery $query, string $prefix): void
    {
        $config = (array) config('services.registro_imprese');
        $paths = (array) ($config['paths'] ?? []);
        $timeout = (int) ($config['timeout'] ?? 10);
        $base = rtrim((string) ($config['base_url'] ?? ''), '/');
        $pecBase = rtrim((string) ($config['pec_base_url'] ?? $base), '/');
        $token = (string) $config['token'];

        $request = static fn (string $name) => $pool->as($prefix.$name)->timeout($timeout)->withToken($token)->acceptJson();

        if ($query->type === RegistryQueryType::CompanyName) {
            $params = ['companyName' => $query->normalized, 'dryRun' => 0, 'limit' => $query->limit];
            if ($query->canton !== null) {
                $params['province'] = strtoupper($query->canton);
            }
            $request('search')->get($base.$paths['search'], $params);

            return;
        }

        $key = $this->keyOf($query);
        $request('company')->get($base.str_replace('{key}', $key, (string) $paths['company']));
        $request('sdi')->get($base.str_replace('{key}', $key, (string) $paths['sdi']));
        $request('pec')->get($pecBase.str_replace('{key}', $key, (string) $paths['pec']));
    }

    public function normalize(array $responses, RegistryLookupQuery $query): array
    {
        $results = [];

        if ($query->type === RegistryQueryType::CompanyName) {
            $body = RegistryResponses::json($responses['search'] ?? null);
            foreach ($this->records($body) as $record) {
                $result = $this->fromRecord($record, null, null, $query);
                if ($result !== null) {
                    $results[] = $result;
                }
            }

            return $results;
        }

        $company = RegistryResponses::json($responses['company'] ?? null);
        $sdi = RegistryResponses::json($responses['sdi'] ?? null);
        $pec = RegistryResponses::json($responses['pec'] ?? null);

        foreach ($this->records($company) as $record) {
            $result = $this->fromRecord(
                $record,
                RegistryResponses::text($this->first($this->records($sdi))['sdiCode'] ?? $this->first($this->records($sdi))['recipientCode'] ?? null),
                RegistryResponses::text($this->first($this->records($pec))['pec'] ?? $this->first($this->records($pec))['pecAddress'] ?? null),
                $query,
            );
            if ($result !== null) {
                $results[] = $result;
            }
        }

        return $results;
    }

    /**
     * @param  array<string, mixed>  $record
     */
    private function fromRecord(array $record, ?string $sdi, ?string $pec, RegistryLookupQuery $query): ?BusinessRegistryLookupResult
    {
        $name = RegistryResponses::text($record['companyName'] ?? $record['denomination'] ?? null);
        if ($name === null) {
            return null;
        }

        $office = (array) ($record['address']['registeredOffice'] ?? $record['address'] ?? []);
        $street = RegistryResponses::text($office['streetName'] ?? $office['street'] ?? null);
        $vat = ItalianVatValidator::normalize(RegistryResponses::text($record['vatCode'] ?? null));
        $taxCode = ItalianFiscalCodeValidator::normalize(RegistryResponses::text($record['taxCode'] ?? null));
        $rea = RegistryResponses::text($record['reaCode'] ?? $record['rea'] ?? null);
        $province = RegistryResponses::text($record['cciaa'] ?? $office['province'] ?? null);
        $legalFormText = RegistryResponses::text($record['detailedLegalForm']['description'] ?? $record['legalForm'] ?? null);
        $legalForm = LegalForm::fromText($legalFormText);
        if ($legalForm === LegalForm::Other) {
            $legalForm = LegalForm::fromText($name);
        }
        $capital = $record['shareCapital'] ?? $record['capital']['amount'] ?? null;
        $sdi ??= RegistryResponses::text($record['sdiCode'] ?? null);
        $pec ??= RegistryResponses::text($record['pec'] ?? null);

        return new BusinessRegistryLookupResult(
            registrySource: RegistrySource::ItalianBusinessRegisterCciaa,
            legalName: $name,
            italianVatNumber: $vat,
            taxCodeCodiceFiscale: $taxCode,
            reaNumberAndProvince: $rea !== null ? ($province !== null ? strtoupper($province).'-'.$rea : $rea) : null,
            shareCapital: is_numeric($capital) ? number_format((float) $capital, 2, '.', '') : null,
            legalForm: $legalForm,
            vatActiveStatus: VatActiveStatus::fromRegistryText(RegistryResponses::text($record['activityStatus'] ?? $record['status'] ?? null)),
            sdiRecipientCode7: $sdi !== null && strlen($sdi) === 7 ? strtoupper($sdi) : null,
            pecAddress: $pec !== null ? strtolower($pec) : null,
            registeredAddress: new RegisteredAddress(
                street: $street,
                houseNumber: RegistryResponses::text($office['streetNumber'] ?? null),
                postalCode: RegistryResponses::text($office['zipCode'] ?? $office['postalCode'] ?? null),
                city: RegistryResponses::text($office['town'] ?? $office['city'] ?? null),
                region: RegistryResponses::text($office['province'] ?? null),
                countryIso: 'IT',
            ),
            relevance: $query->type === RegistryQueryType::CompanyName
                ? TrigramSimilarity::between(NameNormalizer::normalize($query->normalized), NameNormalizer::normalize($name))
                : 1.0,
        );
    }

    /**
     * The service answers `{data: {...}}`, `{data: [{...}]}` or a bare object/list.
     *
     * @param  array<string, mixed>|null  $body
     * @return list<array<string, mixed>>
     */
    private function records(?array $body): array
    {
        if ($body === null) {
            return [];
        }

        $data = $body['data'] ?? $body;
        if (! is_array($data) || $data === []) {
            return [];
        }

        $records = array_is_list($data) ? $data : [$data];

        return array_values(array_filter($records, 'is_array'));
    }

    /**
     * @param  list<array<string, mixed>>  $records
     * @return array<string, mixed>
     */
    private function first(array $records): array
    {
        return $records[0] ?? [];
    }

    private function keyOf(RegistryLookupQuery $query): string
    {
        return preg_replace('/^IT/', '', $query->normalized) ?? $query->normalized;
    }
}
