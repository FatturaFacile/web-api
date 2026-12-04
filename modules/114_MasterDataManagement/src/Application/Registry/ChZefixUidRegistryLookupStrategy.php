<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Http\Client\Pool;
use Illuminate\Http\Client\Response;
use Modules\MasterDataManagement\Domain\Enums\LegalForm;
use Modules\MasterDataManagement\Domain\Enums\RegistryQueryType;
use Modules\MasterDataManagement\Domain\Enums\RegistrySource;
use Modules\MasterDataManagement\Domain\Enums\VatActiveStatus;
use Modules\MasterDataManagement\Domain\Services\NameNormalizer;
use Modules\MasterDataManagement\Domain\Services\TrigramSimilarity;
use Modules\MasterDataManagement\Domain\Validators\SwissUidValidator;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;
use Modules\MasterDataManagement\Domain\ValueObjects\RegisteredAddress;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;
use SimpleXMLElement;

/**
 * Switzerland: the commercial register (ZEFIX PublicREST: legal name, legal form, seat, register status; search by UID or by name) and the UID-Register
 * of the Federal Statistical Office (BFS/UST web service GetByUID: registered address, legal form, VAT status of the AFC/ESTV). Both calls are queued
 * in the same pool and their answers about the same UID are merged by the handler.
 */
final class ChZefixUidRegistryLookupStrategy implements OfficialBusinessRegistryStrategyInterface
{
    private const string UID_NS = 'http://www.uid.admin.ch/xmlns/uid-wse';

    /**
     * Legal form codes of the UID-Register (catalogue of the Federal Statistical Office) mapped to the normalised form.
     */
    private const array BFS_LEGAL_FORMS = [
        '0101' => LegalForm::DittaIndividuale,
        '0106' => LegalForm::SA_AG,
        '0107' => LegalForm::Sagl_GmbH,
    ];

    public function key(): string
    {
        return 'ch';
    }

    public function supports(RegistryLookupQuery $query): bool
    {
        if (! $query->allowsCountry('CH')) {
            return false;
        }

        return $query->type === RegistryQueryType::SwissUid
            || ($query->type === RegistryQueryType::CompanyName && ($query->country === null || $query->country === 'CH'));
    }

    public function dispatch(Pool $pool, RegistryLookupQuery $query): void
    {
        $zefix = (array) config('services.zefix');
        if (! empty($zefix['username'])) {
            $payload = ['languageKey' => 'it', 'maxEntries' => $query->limit, 'offset' => 0, 'activeOnly' => false];
            if ($query->type === RegistryQueryType::SwissUid) {
                $payload['uid'] = str_replace(['CHE-', '.'], ['CHE', ''], $query->normalized);
            } else {
                $payload['name'] = $query->normalized;
            }

            $pool->as($this->key().':zefix')
                ->timeout((int) ($zefix['timeout'] ?? 8))
                ->withBasicAuth((string) $zefix['username'], (string) ($zefix['password'] ?? ''))
                ->acceptJson()->asJson()
                ->post(rtrim((string) $zefix['base_url'], '/').'/firm/search.json', $payload);
        }

        if ($query->type === RegistryQueryType::SwissUid && SwissUidValidator::isValid($query->normalized)) {
            $uid = (array) config('services.uid_bfs');
            [$category, $number] = [substr($query->normalized, 0, 3), str_replace('.', '', substr($query->normalized, 4))];

            $pool->as($this->key().':uid')
                ->timeout((int) ($uid['timeout'] ?? 8))
                ->withHeaders(['SOAPAction' => '"'.self::UID_NS.'/IPublicServices/GetByUID"'])
                ->withBody($this->getByUidEnvelope($category, $number), 'text/xml; charset=utf-8')
                ->post((string) $uid['endpoint']);
        }
    }

    public function normalize(array $responses, RegistryLookupQuery $query): array
    {
        $results = [];

        $firms = RegistryResponses::json($responses['zefix'] ?? null);
        $list = $firms === null ? [] : (array) ($firms['list'] ?? (array_is_list($firms) ? $firms : []));
        foreach ($list as $firm) {
            if (is_array($firm) && ($result = $this->fromZefixFirm($firm, $query)) !== null) {
                $results[] = $result;
            }
        }

        if (($uidResponse = $responses['uid'] ?? null) instanceof Response && $uidResponse->successful() && ($result = $this->fromUidResponse($uidResponse->body(), $query)) !== null) {
            $results[] = $result;
        }

        return $results;
    }

    /**
     * @param  array<string, mixed>  $firm
     */
    private function fromZefixFirm(array $firm, RegistryLookupQuery $query): ?BusinessRegistryLookupResult
    {
        $name = RegistryResponses::text($firm['name'] ?? null);
        if ($name === null) {
            return null;
        }

        $uid = SwissUidValidator::normalize(RegistryResponses::text($firm['uidFormatted'] ?? $firm['uid'] ?? null));
        $status = strtoupper((string) ($firm['status'] ?? ''));
        $form = $firm['legalForm'] ?? [];
        $legalForm = LegalForm::fromText(RegistryResponses::text($form['shortName'] ?? null).' '.RegistryResponses::text($form['name'] ?? null));
        if ($legalForm === LegalForm::Other) {
            $legalForm = LegalForm::fromText($name);
        }

        return new BusinessRegistryLookupResult(
            registrySource: RegistrySource::SwissZefixUidBfs,
            legalName: $name,
            uidCheNumber: $uid,
            legalForm: $legalForm,
            vatActiveStatus: match (true) {
                $status === 'ACTIVE' => VatActiveStatus::Active,
                $status === 'BEING_CANCELLED' => VatActiveStatus::Liquidation,
                $status === 'CANCELLED' => VatActiveStatus::Ceased,
                default => VatActiveStatus::Unknown,
            },
            registeredAddress: new RegisteredAddress(city: RegistryResponses::text($firm['legalSeat'] ?? null), countryIso: 'CH'),
            relevance: $this->relevance($name, $uid, $query),
        );
    }

    private function fromUidResponse(string $xml, RegistryLookupQuery $query): ?BusinessRegistryLookupResult
    {
        $document = $this->parseXml($xml);
        if ($document === null) {
            return null;
        }

        $first = static function (string $localName) use ($document): ?string {
            $nodes = $document->xpath('//*[local-name()="'.$localName.'"]');
            $value = is_array($nodes) && $nodes !== [] ? trim((string) $nodes[0]) : '';

            return $value === '' ? null : $value;
        };

        $name = $first('organisationName') ?? $first('legalName');
        if ($name === null) {
            return null;
        }

        $legalForm = self::BFS_LEGAL_FORMS[$first('legalForm') ?? ''] ?? LegalForm::fromText($name);
        // BFS VAT status: 2 = liable to VAT (registered), 1/3 = not (or no longer) liable; a liquidation date means the entity winds up.
        $vatStatus = match ($first('vatStatus')) {
            '2' => $first('vatLiquidationDate') !== null ? VatActiveStatus::Liquidation : VatActiveStatus::Active,
            '1', '3' => VatActiveStatus::Inactive,
            default => VatActiveStatus::Unknown,
        };

        return new BusinessRegistryLookupResult(
            registrySource: RegistrySource::SwissZefixUidBfs,
            legalName: $name,
            uidCheNumber: $query->normalized,
            legalForm: $legalForm,
            vatActiveStatus: $vatStatus,
            registeredAddress: new RegisteredAddress(
                street: $first('street'),
                houseNumber: $first('houseNumber'),
                postalCode: $first('swissZipCode'),
                city: $first('town'),
                region: $first('cantonAbbreviation'),
                countryIso: $first('countryIdISO2') ?? 'CH',
            ),
            relevance: 1.0,
        );
    }

    private function relevance(string $name, ?string $uid, RegistryLookupQuery $query): float
    {
        if ($query->type === RegistryQueryType::SwissUid) {
            return $uid === $query->normalized ? 1.0 : 0.5;
        }

        return TrigramSimilarity::between(NameNormalizer::normalize($query->normalized), NameNormalizer::normalize($name));
    }

    private function getByUidEnvelope(string $category, string $number): string
    {
        return '<?xml version="1.0" encoding="utf-8"?>'
            .'<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:uid="'.self::UID_NS.'" xmlns:sh="http://www.uid.admin.ch/xmlns/uid-wse-shared/2">'
            .'<soapenv:Header/><soapenv:Body><uid:GetByUID><uid:uid>'
            .'<sh:uidOrganisationIdCategorie>'.htmlspecialchars($category, ENT_XML1).'</sh:uidOrganisationIdCategorie>'
            .'<sh:uidOrganisationId>'.htmlspecialchars($number, ENT_XML1).'</sh:uidOrganisationId>'
            .'</uid:uid></uid:GetByUID></soapenv:Body></soapenv:Envelope>';
    }

    private function parseXml(string $xml): ?SimpleXMLElement
    {
        $previous = libxml_use_internal_errors(true);
        try {
            $document = simplexml_load_string($xml, SimpleXMLElement::class, LIBXML_NONET | LIBXML_NOERROR | LIBXML_NOWARNING);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }

        return $document instanceof SimpleXMLElement ? $document : null;
    }
}
