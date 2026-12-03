<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the collaboration module (translation group COLLAB_WS, seeded by CollaborationWorkspaceTranslationsSeeder) in it / de / fr / en:
 * card and message labels, the link preview and Copilot wrappers, the calendar titles and the API messages. The Italian text serves it-CH and it-IT, the
 * German text de-CH and the French text fr-CH. A tenant row overrides the global one.
 */
final class CollaborationDictionary
{
    public const string GROUP = 'COLLAB_WS';

    /** @var array<string, array<string, string>> */
    private array $loaded = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * The dictionary language of a locale code (it-CH, de-CH, fr-CH, en, it-IT, ...): it, de, fr or en.
     */
    public function language(?string $locale): string
    {
        $language = strtolower(substr((string) $locale, 0, 2));

        return in_array($language, TranslationSeeder::LOCALES, true) ? $language : 'en';
    }

    /**
     * @return array<string, string> key => text
     */
    public function texts(?string $locale): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $language = $this->language($locale);
        $memo = (string) $tenantId.'|'.$language;

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $rows = DB::table('translations')
            ->where('locale', $language)
            ->where('group', self::GROUP)
            ->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);

        $texts = [];

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->loaded[$memo] = $texts;
    }

    /**
     * One text with its {placeholders} replaced; the key itself when the text is not seeded.
     *
     * @param  array<string, mixed>  $replace
     */
    public function text(?string $locale, string $key, array $replace = []): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', is_scalar($value) ? (string) $value : '', $text);
        }

        return $text;
    }

    /**
     * The text in the language of the current request (API messages).
     *
     * @param  array<string, mixed>  $replace
     */
    public function message(string $key, array $replace = []): string
    {
        return $this->text(app()->getLocale(), $key, $replace);
    }

    /**
     * Forgets what was read, after the dictionary changed or the tenant context switched.
     */
    public function flush(): void
    {
        $this->loaded = [];
    }
}
