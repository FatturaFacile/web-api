<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\PublicAdministration\Application\Contracts\IpaDirectory;
use Modules\PublicAdministration\Application\DTOs\IpaLookupResult;
use Modules\PublicAdministration\Domain\Enums\IpaLookupStatus;
use Modules\PublicAdministration\Domain\Exceptions\IpaDirectoryUnavailable;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;
use Modules\PublicAdministration\Models\IpaOffice;

/**
 * Verifies a Codice Univoco Ufficio against the IPA registry: the local cache first (the registry loaded by `ipa:sync` or by the import), then the online
 * directory when it is enabled and the cache does not know the code or is stale. While the directory cannot be reached the cache answers, whatever its age;
 * with neither the code cannot be verified (status unavailable) and an unknown code is never accepted.
 */
final class IpaRegistry
{
    public function __construct(private readonly IpaDirectory $directory, private readonly TenantContext $tenantContext) {}

    public function lookup(?string $code, bool $refresh = false): IpaLookupResult
    {
        $code = PaCodeValidator::normalize($code);

        if (! PaCodeValidator::isValidIpaCode($code)) {
            return new IpaLookupResult(IpaLookupStatus::NotFound, null, 'none', 'format');
        }

        $local = $this->local($code);
        $syncedAt = $local?->synced_at;
        $fresh = $syncedAt !== null && $syncedAt->greaterThan(now()->subDays((int) config('public_administration.ipa.stale_days', 30)));

        if ($local !== null && $fresh && ! $refresh) {
            return $this->result($local, 'local');
        }

        if (! (bool) config('public_administration.ipa.remote_enabled', false)) {
            return $local !== null ? $this->result($local, 'local') : $this->unknown();
        }

        try {
            $record = $this->directory->find($code);
        } catch (IpaDirectoryUnavailable) {
            return $local !== null ? $this->result($local, 'local') : new IpaLookupResult(IpaLookupStatus::Unavailable, null, 'none', 'directory');
        }

        if ($record === null) {
            return new IpaLookupResult(IpaLookupStatus::NotFound, null, 'remote');
        }

        return $this->result($this->store($record), 'remote');
    }

    /**
     * Verifies the office code of a customer and keeps the outcome on it (the snapshot shown on the forms and read by the invoice checks).
     */
    public function verifyContact(Contact $contact, bool $refresh = true): IpaLookupResult
    {
        $result = $this->lookup($contact->sdi_code, $refresh);

        if ($result->status === IpaLookupStatus::Unavailable) {
            return $result;
        }

        $office = $result->office;
        $contact->forceFill([
            'ipa_status' => $result->isVerified() ? 'active' : $result->status->value,
            'ipa_verified_at' => $result->isVerified() ? now() : null,
            'ipa_office_name' => $office?->office_name,
            'ipa_administration_name' => $office?->administration_name,
        ]);

        if ($result->isVerified()) {
            $contact->is_public_administration = true;
            $contact->is_healthcare_entity = $contact->is_healthcare_entity || (bool) $office?->is_healthcare;
        }

        $contact->save();

        return $result;
    }

    /**
     * Whether a customer verified earlier can still be trusted while the registry is not reachable.
     */
    public function withinGrace(Contact $contact): bool
    {
        return $contact->ipa_status === 'active'
            && $contact->ipa_verified_at !== null
            && CarbonImmutable::parse($contact->ipa_verified_at)->greaterThan(now()->subDays((int) config('public_administration.ipa.offline_grace_days', 90)));
    }

    /**
     * Inserts or refreshes an office of the registry.
     *
     * @param  array{office_code: string, office_name: ?string, administration_code: ?string, administration_name: ?string, fiscal_code: ?string, city: ?string, province: ?string, pec: ?string, status: string, e_invoicing_active: bool, split_payment_applicable: ?bool, is_healthcare: bool}  $record
     */
    public function store(array $record, string $source = 'api'): IpaOffice
    {
        return IpaOffice::query()->ownedBy($this->tenantContext->getTenantId())->updateOrCreate(['office_code' => $record['office_code']], [
            ...$record,
            'source' => $source,
            'synced_at' => now(),
        ]);
    }

    private function local(string $code): ?IpaOffice
    {
        return IpaOffice::query()->where('office_code', $code)->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')->first();
    }

    private function result(IpaOffice $office, string $source): IpaLookupResult
    {
        return new IpaLookupResult($office->isActive() ? IpaLookupStatus::Verified : IpaLookupStatus::Inactive, $office, $source);
    }

    /**
     * An empty cache cannot tell an unknown code from a registry never loaded: it is "unavailable" rather than "not found".
     */
    private function unknown(): IpaLookupResult
    {
        return IpaOffice::query()->exists()
            ? new IpaLookupResult(IpaLookupStatus::NotFound, null, 'local')
            : new IpaLookupResult(IpaLookupStatus::Unavailable, null, 'none', 'empty_registry');
    }
}
