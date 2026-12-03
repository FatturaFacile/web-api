<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\VoiceAssistantPromptTexts;
use Database\Seeders\Translations\VoiceAssistantSpokenTexts;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\VoiceAssistants\Application\Services\VoiceTextRepository;
use Modules\VoiceAssistants\Models\VoiceTextTemplate;

/**
 * Fills the global (tenant free) texts of the voice assistants (Mod 121): the spoken answers, the prompts and the sample utterances, in Italian (it-IT and
 * it-CH), English (en-US), German (de-CH) and French (fr-CH). Idempotent: a missing text is inserted, a changed one is updated, a text that a company
 * wrote for itself is never touched. The rows are written with the query builder so a reseed does not flood the audit ledger with text entries.
 */
final class VoiceAssistantTextSeeder extends GlobalDataSeeder
{
    /** @var array<string, list<string>> language => the locales that read its text */
    private const array LOCALES = [
        'it' => ['it-IT', 'it-CH'],
        'en' => ['en-US'],
        'de' => ['de-CH'],
        'fr' => ['fr-CH'],
    ];

    protected function seedGlobalData(): void
    {
        $now = now();

        DB::transaction(function () use ($now): void {
            foreach (self::LOCALES as $language => $locales) {
                $sets = [
                    VoiceTextTemplate::KIND_SPOKEN => VoiceAssistantSpokenTexts::all($language),
                    VoiceTextTemplate::KIND_PROMPT => VoiceAssistantPromptTexts::promptsFor($language),
                    VoiceTextTemplate::KIND_UTTERANCE => VoiceAssistantPromptTexts::utterances($language),
                ];

                foreach ($locales as $locale) {
                    foreach ($sets as $kind => $texts) {
                        $this->write($kind, $locale, $texts, $now);
                    }
                }
            }
        });

        app(VoiceTextRepository::class)->flush();
    }

    /**
     * @param  array<string, string>  $texts
     */
    private function write(string $kind, string $locale, array $texts, \DateTimeInterface $now): void
    {
        $existing = DB::table('voice_text_templates')
            ->whereNull('tenant_id')
            ->where('kind', $kind)
            ->where('locale', $locale)
            ->whereNull('deleted_at')
            ->pluck('body', 'template_key')
            ->all();

        $insert = [];

        foreach ($texts as $key => $body) {
            if (! array_key_exists($key, $existing)) {
                $insert[] = [
                    'id' => (string) Str::uuid7(), 'tenant_id' => null, 'kind' => $kind, 'template_key' => $key, 'locale' => $locale, 'body' => $body,
                    'created_at' => $now, 'updated_at' => $now,
                ];

                continue;
            }

            if ($existing[$key] !== $body) {
                DB::table('voice_text_templates')->whereNull('tenant_id')->where('kind', $kind)->where('locale', $locale)->where('template_key', $key)->update(['body' => $body, 'updated_at' => $now]);
            }
        }

        foreach (array_chunk($insert, 200) as $chunk) {
            DB::table('voice_text_templates')->insert($chunk);
        }
    }
}
