<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Services;

use App\Models\Contact;
use Modules\MasterDataManagement\Application\Handlers\LookupCompanyInOfficialRegistriesHandler;
use Modules\MasterDataManagement\Application\Queries\LookupCompanyInOfficialRegistriesQuery;
use Modules\MasterDataManagement\Domain\Enums\RegistryScope;
use Modules\MasterDataManagement\Domain\Enums\VatActiveStatus;
use Modules\MasterDataManagement\Domain\Validators\SwissUidValidator;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;

/**
 * Certifies one stored partner against the official registries by its identifier (UID, VAT number or tax code — never by name, a name is not a proof):
 * the registry metadata is written (source, REA, share capital, legal form, VAT status, verification time) and the SDI code and PEC are only filled when the
 * partner has none, so a deliberate value of the user is never overwritten. The identifiers and the legal name are never changed here.
 */
final class PartnerRegistryEnricher
{
    public function __construct(private readonly LookupCompanyInOfficialRegistriesHandler $lookup) {}

    /**
     * The identifier of the partner that can be looked up, or null when it has none.
     */
    public function lookupTerm(Contact $partner): ?string
    {
        $uid = trim((string) $partner->uid_number);
        if ($uid !== '' && SwissUidValidator::looksLikeUid($uid)) {
            return $uid;
        }

        $vat = trim((string) $partner->vat_number);
        if ($vat !== '') {
            if (SwissUidValidator::looksLikeUid($vat)) {
                return $vat;
            }

            return preg_match('/^[A-Za-z]{2}/', $vat) === 1 ? $vat : strtoupper((string) $partner->country).$vat;
        }

        $fiscal = trim((string) $partner->fiscal_code);

        return $fiscal !== '' && strtoupper((string) $partner->country) === 'IT' ? $fiscal : null;
    }

    /**
     * @return 'enriched'|'not_found'|'no_identifier'|'unavailable'
     */
    public function enrich(Contact $partner): string
    {
        $term = $this->lookupTerm($partner);
        if ($term === null) {
            return 'no_identifier';
        }

        $outcome = $this->lookup->handle(new LookupCompanyInOfficialRegistriesQuery($term, RegistryScope::Auto, strtoupper((string) $partner->country) ?: null, null, 1));
        $result = $outcome->results[0] ?? null;

        if (! $result instanceof BusinessRegistryLookupResult) {
            return $outcome->warnings !== [] ? 'unavailable' : 'not_found';
        }

        $updates = array_filter([
            'registry_source' => $result->registrySource->value,
            'rea_number_province' => $result->reaNumberAndProvince,
            'share_capital' => $result->shareCapital,
            'legal_form' => $result->legalForm->value,
            'vat_active_status' => $result->vatActiveStatus !== VatActiveStatus::Unknown ? $result->vatActiveStatus->value : null,
        ], static fn (mixed $value): bool => $value !== null);

        if (blank($partner->sdi_code) && $result->sdiRecipientCode7 !== null) {
            $updates['sdi_code'] = $result->sdiRecipientCode7;
        }
        if (blank($partner->pec) && $result->pecAddress !== null) {
            $updates['pec'] = $result->pecAddress;
        }

        $updates['registry_last_verified_at'] = now();
        $partner->fill($updates)->save();

        return 'enriched';
    }
}
