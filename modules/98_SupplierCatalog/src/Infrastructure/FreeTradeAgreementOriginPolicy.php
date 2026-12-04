<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Infrastructure;

use App\Models\FreeTradeAgreement;
use Modules\SupplierCatalog\Contracts\PreferentialOriginPolicy;

/**
 * Resolves the agreement the same way the customs origin evaluation of the invoices does: the active agreements whose partner
 * countries cover both countries, the one the article names winning over the alphabetical first.
 */
final class FreeTradeAgreementOriginPolicy implements PreferentialOriginPolicy
{
    public function agreementBetween(string $originCountry, string $destinationCountry, ?string $preferredCode = null): ?array
    {
        $origin = strtoupper($originCountry);
        $destination = strtoupper($destinationCountry);

        if ($origin === '' || $destination === '' || $origin === $destination) {
            return null;
        }

        $candidates = FreeTradeAgreement::query()->active()->orderBy('code')->get()
            ->filter(static fn (FreeTradeAgreement $agreement): bool => $agreement->coversCountries($origin, $destination));

        $chosen = ($preferredCode !== null ? $candidates->firstWhere('code', $preferredCode) : null) ?? $candidates->first();

        if ($chosen === null) {
            return null;
        }

        return [
            'code' => (string) $chosen->code,
            'supports_rex' => (bool) $chosen->supports_rex,
            'supports_approved_exporter' => (bool) $chosen->supports_approved_exporter,
        ];
    }
}
