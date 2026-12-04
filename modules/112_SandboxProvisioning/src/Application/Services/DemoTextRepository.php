<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use Modules\SandboxProvisioning\Models\DemoUiContent;

/**
 * The localized texts of the demo screens, read from demo_ui_contents (written by the seeder). A key missing in the requested language falls back to
 * English, so a screen never shows a bare key. One query per language and request.
 */
final class DemoTextRepository
{
    public const array LOCALES = ['it', 'en', 'de', 'fr'];

    /** @var array<string, array<string, string>> */
    private array $memo = [];

    /**
     * @return array<string, string> key => text
     */
    public function texts(string $locale): array
    {
        $locale = self::normalize($locale);

        if (isset($this->memo[$locale])) {
            return $this->memo[$locale];
        }

        $rows = DemoUiContent::query()->whereIn('locale', array_unique(['en', $locale]))->get(['content_key', 'locale', 'text']);
        $texts = [];

        foreach ($rows->where('locale', 'en') as $row) {
            $texts[$row->content_key] = $row->text;
        }

        foreach ($rows->where('locale', $locale) as $row) {
            $texts[$row->content_key] = $row->text;
        }

        ksort($texts);

        return $this->memo[$locale] = $texts;
    }

    public function text(string $locale, string $key, string $default = ''): string
    {
        return $this->texts($locale)[$key] ?? $default;
    }

    /**
     * Language of the demo screens: the primary subtag of the requested locale when it is supported, Italian otherwise (the default of the Swiss and Italian demos).
     */
    public static function normalize(?string $locale): string
    {
        $short = strtolower(substr((string) $locale, 0, 2));

        return in_array($short, self::LOCALES, true) ? $short : 'it';
    }
}
