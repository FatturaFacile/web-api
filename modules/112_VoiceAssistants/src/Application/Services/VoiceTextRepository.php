<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Models\VoiceTextTemplate;

/**
 * Reads the localised texts of the voice assistants from the database (filled by VoiceTextTemplateSeeder). A text of the company wins over the global
 * default; a locale without its own text falls back to the other locale of the same language, so it-CH reads the it-IT text and the other way round.
 * A key that exists nowhere is returned as the key itself, which the tests catch.
 */
final class VoiceTextRepository
{
    /** @var array<string, array<string, string>> */
    private array $memo = [];

    public function text(string $kind, string $key, VoiceLocale $locale): string
    {
        $texts = $this->loaded($kind, $locale);

        return $texts[$key] ?? $key;
    }

    public function has(string $kind, string $key, VoiceLocale $locale): bool
    {
        return array_key_exists($key, $this->loaded($kind, $locale));
    }

    /**
     * @return array<string, string> key => text, for one kind and locale (tenant texts over global ones)
     */
    public function all(string $kind, VoiceLocale $locale): array
    {
        return $this->loaded($kind, $locale);
    }

    /**
     * @return list<string> the keys of one kind that start with the prefix, in the order of their sequence suffix
     */
    public function keysWithPrefix(string $kind, string $prefix, VoiceLocale $locale): array
    {
        $keys = array_values(array_filter(array_keys($this->loaded($kind, $locale)), static fn (string $key): bool => str_starts_with($key, $prefix)));
        sort($keys, SORT_NATURAL);

        return $keys;
    }

    public function flush(): void
    {
        $this->memo = [];
    }

    /**
     * @return array<string, string>
     */
    private function loaded(string $kind, VoiceLocale $locale): array
    {
        $tenant = (string) (app(TenantContext::class)->getTenantId() ?? 'global');
        $memoKey = $tenant.'|'.$kind.'|'.$locale->value;

        if (isset($this->memo[$memoKey])) {
            return $this->memo[$memoKey];
        }

        $siblings = $this->siblingLocales($locale);
        $rows = VoiceTextTemplate::query()
            ->where('kind', $kind)
            ->whereIn('locale', $siblings)
            ->get(['tenant_id', 'template_key', 'locale', 'body']);

        $resolved = [];

        // Rank: tenant text of the locale, tenant text of the sibling, global text of the locale, global text of the sibling.
        $ranked = $rows->sortBy(static fn (VoiceTextTemplate $row): int => ($row->tenant_id === null ? 2 : 0) + ($row->locale === $siblings[0] ? 0 : 1));

        foreach ($ranked as $row) {
            $resolved[$row->template_key] ??= $row->body;
        }

        return $this->memo[$memoKey] = $resolved;
    }

    /**
     * @return list<string> the locale itself first, then the other locales of its language
     */
    private function siblingLocales(VoiceLocale $locale): array
    {
        $siblings = [$locale->value];

        foreach (VoiceLocale::cases() as $candidate) {
            if ($candidate !== $locale && $candidate->language() === $locale->language()) {
                $siblings[] = $candidate->value;
            }
        }

        return $siblings;
    }
}
