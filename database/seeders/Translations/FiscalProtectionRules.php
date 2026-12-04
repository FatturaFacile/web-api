<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use Illuminate\Support\Facades\DB;

/**
 * The fiscal protection of the system dictionary (i18n customizer, Mod 131): which keys carry a legally mandatory text.
 *
 * HARD_BLOCK: the statutory wording of official prints, XML and notices (SIX QR-bill headings, LIVA / MWST notices, FatturaPA SDI
 * "Natura" codes, DPR 633/72 notices): no tenant can customise it.
 * WARN_UI_ONLY: the label of a fiscal concept in the user interface (QR-bill, SDI, MWST, LIVA, Natura, DPR 633/72): customisable after an
 * acknowledgement, while the official generators keep reading the system text (SystemTranslationReader).
 *
 * The rules are LIKE patterns (escape character `\`) over the keys of the system dictionary. The dictionary seeder replaces the rows on
 * every run, so {@see self::apply()} runs after it.
 */
final class FiscalProtectionRules
{
    public const string HARD_BLOCK = 'HARD_BLOCK';

    public const string WARN_UI_ONLY = 'WARN_UI_ONLY';

    public const string REASON_STATUTORY = 'I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY';

    public const string REASON_FISCAL_LABEL = 'I18N_CUSTOMIZER.PROTECTION.REASON_FISCAL_LABEL';

    /**
     * @return list<array{pattern: string, mode: string, reason: string, note: string}>
     */
    public static function rules(): array
    {
        $statutory = static fn (string $pattern, string $note): array => ['pattern' => $pattern, 'mode' => self::HARD_BLOCK, 'reason' => self::REASON_STATUTORY, 'note' => $note];
        $label = static fn (string $pattern, string $note): array => ['pattern' => $pattern, 'mode' => self::WARN_UI_ONLY, 'reason' => self::REASON_FISCAL_LABEL, 'note' => $note];

        return [
            $statutory('statutory.ch.qr\_bill.%', 'SIX Swiss QR-Bill mandatory headings and labels'),
            $statutory('statutory.ch.%', 'Swiss VAT (LIVA / MWST / TVA / IVA) statutory notices, UID, flat-rate notice, nLPD notice'),
            $statutory('statutory.it.natura.%', 'FatturaPA SDI "Natura" codes N1 to N7'),
            $statutory('statutory.it.%', 'DPR 633/72 statutory notices (art. 10, 17, 17-ter), virtual stamp, GDPR art. 12 notice'),
            $label('GL.VAT\_MWST\_%', 'MWST basis and method labels of the VAT ledger'),
            $label('%QR\_BILL%', 'QR-Bill labels of the interface'),
            $label('%.SDI\_%', 'SDI labels of the interface'),
            $label('%\_SDI', 'SDI labels of the interface'),
            $label('%\_SDI\_%', 'SDI labels of the interface'),
            $label('%\_NATURA\_%', 'Natura code labels of the interface'),
            $label('%.NATURA\_%', 'Natura code labels of the interface'),
            $label('%.NATURA', 'Natura code labels of the interface'),
            $label('%\_MWST\_%', 'MWST labels of the interface'),
            $label('%.MWST\_%', 'MWST labels of the interface'),
            $label('%\_MWST', 'MWST labels of the interface'),
            $label('%\_LIVA\_%', 'LIVA labels of the interface'),
            $label('%.LIVA\_%', 'LIVA labels of the interface'),
            $label('%\_LIVA', 'LIVA labels of the interface'),
            $label('%DPR\_633%', 'DPR 633/72 labels of the interface'),
        ];
    }

    /**
     * Stamps the protection on the system rows (no tenant) the rules match. A statutory rule always wins; a label rule never
     * downgrades a key that is already a statutory text. Returns the number of rows touched.
     */
    public static function apply(): int
    {
        $column = DB::connection()->getQueryGrammar()->wrap('key');
        $touched = 0;

        foreach (self::rules() as $rule) {
            $query = DB::table('translations')->whereNull('tenant_id')->whereRaw($column." LIKE ? ESCAPE '\\'", [$rule['pattern']]);

            if ($rule['mode'] === self::WARN_UI_ONLY) {
                $query->whereNull('protection_mode')->where('is_locked', false);
            } else {
                $query->where(static fn ($q) => $q->whereNull('protection_mode')->orWhere('protection_mode', '!=', self::HARD_BLOCK));
            }

            $values = ['protection_mode' => $rule['mode'], 'protection_reason_key' => $rule['reason']];

            if ($rule['mode'] === self::HARD_BLOCK) {
                $values['is_locked'] = true;
            }

            $touched += $query->update($values);
        }

        return $touched;
    }
}
