<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Services;

use App\Models\Contact;
use Illuminate\Support\Facades\DB;
use Modules\MasterDataManagement\Domain\Services\NameNormalizer;
use Modules\MasterDataManagement\Domain\Services\PartnerKeyNormalizer;
use Modules\MasterDataManagement\Domain\Services\PhoneticEncoder;

/**
 * The indexed search columns of a partner (`normalized_legal_name`, `phonetic_code`, `normalized_phone`, `email_domain`). The contact observer keeps
 * them in step on every save; `backfill()` fills them for the partners stored before the module existed.
 */
final class PartnerSearchKeys
{
    /**
     * @param  array<string, mixed>  $attributes  company_name, first_name, last_name, phone, email
     * @return array{normalized_legal_name: string|null, phonetic_code: string|null, normalized_phone: string|null, email_domain: string|null}
     */
    public static function forAttributes(array $attributes): array
    {
        $company = trim((string) ($attributes['company_name'] ?? ''));
        $name = $company !== '' ? $company : trim(((string) ($attributes['first_name'] ?? '')).' '.((string) ($attributes['last_name'] ?? '')));
        $normalized = NameNormalizer::normalize($name);

        return [
            'normalized_legal_name' => $normalized === '' ? null : $normalized,
            'phonetic_code' => $normalized === '' ? null : PhoneticEncoder::encode($normalized),
            'normalized_phone' => PartnerKeyNormalizer::phone(isset($attributes['phone']) ? (string) $attributes['phone'] : null),
            'email_domain' => PartnerKeyNormalizer::emailDomain(isset($attributes['email']) ? (string) $attributes['email'] : null),
        ];
    }

    /**
     * Sets the search columns of the contact (no save).
     */
    public static function apply(Contact $contact): void
    {
        foreach (self::forAttributes($contact->getAttributes()) as $column => $value) {
            $contact->setAttribute($column, $value);
        }
    }

    /**
     * Fills the search columns of every partner of the tenant that has none yet; returns the number of partners updated.
     */
    public function backfill(string $tenantId, int $chunk = 200): int
    {
        $updated = 0;

        DB::table('contacts')
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->whereNull('normalized_legal_name')
            ->where(static fn ($query) => $query->whereNotNull('company_name')->orWhereNotNull('last_name')->orWhereNotNull('first_name'))
            ->orderBy('id')
            ->chunkById($chunk, function ($rows) use (&$updated): void {
                foreach ($rows as $row) {
                    $keys = self::forAttributes((array) $row);
                    if ($keys['normalized_legal_name'] === null) {
                        continue;
                    }
                    DB::table('contacts')->where('id', $row->id)->update($keys);
                    $updated++;
                }
            });

        return $updated;
    }
}
