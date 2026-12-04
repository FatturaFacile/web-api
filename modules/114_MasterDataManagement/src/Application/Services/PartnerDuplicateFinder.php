<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Services;

use App\Models\Contact;
use App\Services\Security\FieldEncryptionService;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\MasterDataManagement\Domain\Services\DuplicateScorer;
use Modules\MasterDataManagement\Domain\Services\NameNormalizer;
use Modules\MasterDataManagement\Domain\Services\PartnerKeyNormalizer;
use Modules\MasterDataManagement\Domain\ValueObjects\PartnerFingerprint;
use Modules\MasterDataManagement\Domain\ValueObjects\ScoredMatch;

/**
 * Hybrid duplicate search inside one tenant. Candidates are loaded with exact keys (VAT/UID, tax code, IBAN blind index, phone, mailbox domain), with
 * the phonetic key and with a trigram name prefilter — `pg_trgm similarity()` and `dmetaphone()` on PostgreSQL, indexed prefix/token matches on every
 * other engine — and every candidate is then scored by the same weighted engine, so results do not depend on the database.
 */
final class PartnerDuplicateFinder
{
    public function __construct(
        private readonly DuplicateScorer $scorer,
        private readonly FieldEncryptionService $encryption,
    ) {}

    /**
     * @param  array<string, mixed>  $payload  attributes of the partner about to be saved
     * @return list<array{partner: Contact, match: ScoredMatch}> best first, at or above the minimum score
     */
    public function find(string $tenantId, array $payload, ?string $excludePartnerId = null, ?int $limit = null): array
    {
        $incoming = $this->incomingFingerprint($tenantId, $payload);
        $minScore = (float) config('mdm.duplicates.min_score', 55);
        $limit ??= (int) config('mdm.duplicates.max_results', 10);

        $matches = [];
        foreach ($this->candidates($tenantId, $payload, $incoming, $excludePartnerId) as $partner) {
            $match = $this->scorer->score($incoming, $this->fingerprintOf($partner));
            if ($match !== null && $match->similarityScorePercentage >= $minScore) {
                $matches[] = ['partner' => $partner, 'match' => $match];
            }
        }

        usort($matches, static fn (array $a, array $b): int => $b['match']->similarityScorePercentage <=> $a['match']->similarityScorePercentage);

        return array_slice($matches, 0, $limit);
    }

    public function fingerprintOf(Contact $partner): PartnerFingerprint
    {
        return PartnerFingerprint::fromAttributes($partner->getAttributes(), $partner->getAttribute('iban_bidx'));
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public function incomingFingerprint(string $tenantId, array $payload): PartnerFingerprint
    {
        $iban = PartnerKeyNormalizer::iban(isset($payload['iban']) ? (string) $payload['iban'] : null);

        return PartnerFingerprint::fromAttributes($payload, $iban === null ? null : $this->encryption->blindIndex($iban, $tenantId, 'iban'));
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return iterable<Contact>
     */
    private function candidates(string $tenantId, array $payload, PartnerFingerprint $incoming, ?string $excludePartnerId): iterable
    {
        $query = Contact::query()
            ->where('contacts.tenant_id', $tenantId)
            ->whereNull('contacts.merged_into_partner_id')
            ->when($excludePartnerId !== null, fn (Builder $q) => $q->where('contacts.id', '!=', $excludePartnerId));

        $query->where(function (Builder $any) use ($payload, $incoming): void {
            $hasCondition = false;

            $vatVariants = $this->identifierVariants($payload);
            if ($vatVariants !== []) {
                $any->orWhereIn('contacts.vat_number', $vatVariants)->orWhereIn('contacts.uid_number', $vatVariants);
                $hasCondition = true;
            }

            if ($incoming->taxCode !== null) {
                $any->orWhereIn('contacts.fiscal_code', [$incoming->taxCode, strtolower($incoming->taxCode)]);
                $hasCondition = true;
            }

            if ($incoming->ibanIndex !== null) {
                $any->orWhere('contacts.iban_bidx', $incoming->ibanIndex);
                $hasCondition = true;
            }

            if ($incoming->phone !== null) {
                $any->orWhere('contacts.normalized_phone', $incoming->phone);
                $hasCondition = true;
            }

            if ($incoming->emailDomain !== null) {
                $any->orWhere('contacts.email_domain', $incoming->emailDomain);
                $hasCondition = true;
            }

            if ($incoming->normalizedName !== '') {
                $this->nameConditions($any, $incoming);
                $hasCondition = true;
            }

            if (! $hasCondition) {
                $any->whereRaw('1 = 0');
            }
        });

        if ($incoming->normalizedName !== '' && DB::getDriverName() === 'pgsql') {
            $query->orderByRaw('similarity(contacts.normalized_legal_name, ?) desc nulls last', [$incoming->normalizedName]);
        }

        return $query->limit((int) config('mdm.duplicates.candidate_pool', 300))->get();
    }

    private function nameConditions(Builder $any, PartnerFingerprint $incoming): void
    {
        $name = $incoming->normalizedName;

        $any->orWhere('contacts.normalized_legal_name', $name);

        if ($incoming->phoneticCode !== '') {
            $any->orWhere('contacts.phonetic_code', $incoming->phoneticCode);
        }

        if (DB::getDriverName() === 'pgsql') {
            // pg_trgm (GIN indexed) and fuzzystrmatch Double Metaphone: the candidate pool is then scored by the application engine.
            $floor = max(0.1, (float) config('mdm.duplicates.trigram_floor', 0.45) - 0.15);
            $any->orWhereRaw('similarity(contacts.normalized_legal_name, ?) >= ?', [$name, $floor])
                ->orWhereRaw('dmetaphone(contacts.normalized_legal_name) = dmetaphone(?)', [$name]);

            return;
        }

        $tokens = NameNormalizer::tokens($name);
        $longest = collect($tokens)->sortByDesc(static fn (string $token): int => strlen($token))->first();
        if ($tokens !== []) {
            $any->orWhere('contacts.normalized_legal_name', 'like', $this->escapeLike($tokens[0]).'%');
        }
        if (is_string($longest) && strlen($longest) >= 4) {
            $any->orWhere('contacts.normalized_legal_name', 'like', '%'.$this->escapeLike($longest).'%');
        }
    }

    /**
     * The spellings under which the identifiers are usually stored, so the exact-key lookup uses the index.
     *
     * @param  array<string, mixed>  $payload
     * @return list<string>
     */
    private function identifierVariants(array $payload): array
    {
        $variants = [];
        foreach (['vat_number', 'uid_number'] as $field) {
            $raw = trim((string) ($payload[$field] ?? ''));
            $key = PartnerKeyNormalizer::vat($raw);
            if ($key === null) {
                continue;
            }

            array_push($variants, $raw, $key, 'IT'.$key);

            if (str_starts_with($key, 'CHE') && strlen($key) === 12) {
                $formatted = 'CHE-'.substr($key, 3, 3).'.'.substr($key, 6, 3).'.'.substr($key, 9, 3);
                array_push($variants, $formatted, $formatted.' MWST', $formatted.' TVA', $formatted.' IVA', $key.'MWST');
            }
        }

        return array_values(array_unique(array_filter($variants, static fn (string $v): bool => $v !== '')));
    }

    private function escapeLike(string $value): string
    {
        return addcslashes($value, '%_\\');
    }
}
