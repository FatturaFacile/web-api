<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Persistence;

use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Domain\Contracts\ITranslationProtectionStrategy;
use Modules\Platform\Localization\Customizer\Domain\Enums\ProtectionMode;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\FiscalAcknowledgementRequiredException;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\FiscalProtectedTranslationException;
use Modules\Platform\Localization\Customizer\Domain\ValueObjects\ProtectionDecision;

/**
 * Protects the legally mandatory texts of the Swiss and Italian documents (SIX QR-bill headings, LIVA / MWST notices, the FatturaPA
 * "Natura" codes and the DPR 633/72 statutory notices). The rules live on the system dictionary: a locked row or `protection_mode`
 * HARD_BLOCK cannot be customised, `protection_mode` WARN_UI_ONLY needs an acknowledgement. The strongest mode of any locale wins.
 */
final class FiscalProtectedKeysStrategy implements ITranslationProtectionStrategy
{
    public const string REASON_STATUTORY = 'I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY';

    public const string REASON_FISCAL_LABEL = 'I18N_CUSTOMIZER.PROTECTION.REASON_FISCAL_LABEL';

    public function decide(string $key): ProtectionDecision
    {
        return $this->decideMany([$key])[$key];
    }

    public function decideMany(array $keys): array
    {
        $keys = array_values(array_unique($keys));
        $decisions = array_fill_keys($keys, ProtectionDecision::unprotected());

        foreach (array_chunk($keys, 500) as $chunk) {
            $rows = DB::table('translations')
                ->whereNull('tenant_id')
                ->whereNull('deleted_at')
                ->whereIn('key', $chunk)
                ->where(static fn ($query) => $query->where('is_locked', true)->orWhereNotNull('protection_mode'))
                ->get(['key', 'is_locked', 'protection_mode', 'protection_reason_key']);

            foreach ($rows as $row) {
                $key = (string) $row->key;
                $mode = (bool) $row->is_locked ? ProtectionMode::HardBlock : ProtectionMode::tryFromStored($row->protection_mode === null ? null : (string) $row->protection_mode);

                if ($mode === null || $decisions[$key]->blocks()) {
                    continue;
                }

                if ($decisions[$key]->isProtected() && $mode !== ProtectionMode::HardBlock) {
                    continue;
                }

                $reason = $row->protection_reason_key !== null ? (string) $row->protection_reason_key : ($mode === ProtectionMode::HardBlock ? self::REASON_STATUTORY : self::REASON_FISCAL_LABEL);
                $decisions[$key] = new ProtectionDecision($mode, $reason);
            }
        }

        return $decisions;
    }

    public function allProtected(): array
    {
        $keys = DB::table('translations')
            ->whereNull('tenant_id')
            ->whereNull('deleted_at')
            ->where(static fn ($query) => $query->where('is_locked', true)->orWhereNotNull('protection_mode'))
            ->distinct()
            ->pluck('key')
            ->map(static fn (mixed $key): string => (string) $key)
            ->all();

        return array_filter($this->decideMany($keys), static fn (ProtectionDecision $decision): bool => $decision->isProtected());
    }

    public function assertCustomisable(string $key, bool $acknowledgedFiscalWarning): ProtectionDecision
    {
        $decision = $this->decide($key);

        if ($decision->blocks()) {
            throw new FiscalProtectedTranslationException($key, $decision->reasonKey);
        }

        if ($decision->needsAcknowledgement() && ! $acknowledgedFiscalWarning) {
            throw new FiscalAcknowledgementRequiredException($key, $decision->reasonKey);
        }

        return $decision;
    }
}
