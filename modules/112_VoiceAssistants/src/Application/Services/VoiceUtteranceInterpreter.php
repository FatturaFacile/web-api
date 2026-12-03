<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Support\VoiceIntentSlots;
use Modules\VoiceAssistants\Models\VoiceTextTemplate;

/**
 * Resolves a free transcript (from the speech to text provider, or typed in the console) to an intent and its slots by matching it against the sample
 * utterances of the locale. "register {hours} hours at {job}" becomes a pattern with one named capture per slot; the pattern with the most literal text
 * that matches the whole transcript wins. A bare number while a PIN challenge is open is the spoken PIN.
 */
final class VoiceUtteranceInterpreter
{
    public function __construct(private readonly VoiceTextRepository $texts) {}

    /**
     * @return array{intent: VoiceIntent, slots: array<string, string>}|null
     */
    public function interpret(string $transcript, VoiceLocale $locale, bool $pinChallengeOpen = false): ?array
    {
        $clean = $this->normalise($transcript);

        if ($clean === '') {
            return null;
        }

        if ($pinChallengeOpen && preg_match('/^[\d\s\-.]{3,}$/', $clean) === 1) {
            return ['intent' => VoiceIntent::VerifySpokenSecurityPin, 'slots' => ['pin' => preg_replace('/\D+/', '', $clean) ?? '']];
        }

        $best = null;
        $bestScore = -1;
        $utterances = $this->texts->all(VoiceTextTemplate::KIND_UTTERANCE, $locale);

        foreach ($utterances as $key => $sample) {
            $intent = VoiceIntent::tryFrom((string) strstr($key, '.', true));

            if ($intent === null) {
                continue;
            }

            $slotTypes = [];

            foreach (VoiceIntentSlots::for($intent) as $slot) {
                $slotTypes[$slot['name']] = $slot['type'];
            }

            [$pattern, $literal] = $this->pattern($this->normalise($sample), $slotTypes);

            if (preg_match($pattern, $clean, $matches) !== 1 || $literal <= $bestScore) {
                continue;
            }

            $slots = [];

            foreach ($slotTypes as $name => $type) {
                if (isset($matches[$name]) && $matches[$name] !== '') {
                    $slots[$name] = $this->slotValue($name, $type, trim($matches[$name]), $locale);
                }
            }

            $best = ['intent' => $intent, 'slots' => $slots];
            $bestScore = $literal;
        }

        return $best;
    }

    /**
     * @param  array<string, string>  $slotTypes
     * @return array{0: string, 1: int} the regular expression and the number of literal characters it contains
     */
    private function pattern(string $sample, array $slotTypes): array
    {
        $literal = 0;
        $regex = '';

        foreach (preg_split('/(\{\w+\})/', $sample, -1, PREG_SPLIT_DELIM_CAPTURE | PREG_SPLIT_NO_EMPTY) ?: [] as $part) {
            if (preg_match('/^\{(\w+)\}$/', $part, $slot) === 1) {
                $name = $slot[1];
                $regex .= ($slotTypes[$name] ?? '') === VoiceIntentSlots::TYPE_NUMBER ? '(?<'.$name.'>[\d.,]+)' : '(?<'.$name.'>.+?)';

                continue;
            }

            $literal += mb_strlen(trim($part));
            $regex .= preg_quote($part, '/');
        }

        return ['/^'.$regex.'$/iu', $literal];
    }

    private function slotValue(string $name, string $type, string $value, VoiceLocale $locale): string
    {
        if ($type === VoiceIntentSlots::TYPE_ACTION) {
            return $this->synonymOf($value, ['in' => 'slot.action.in', 'out' => 'slot.action.out'], $locale) ?? $value;
        }

        if ($type === VoiceIntentSlots::TYPE_PICK_MODE) {
            return $this->synonymOf($value, ['warehouse' => 'slot.mode.warehouse', 'production' => 'slot.mode.production'], $locale) ?? $value;
        }

        return $value;
    }

    /**
     * @param  array<string, string>  $keys  canonical value => text key listing its synonyms
     */
    private function synonymOf(string $spoken, array $keys, VoiceLocale $locale): ?string
    {
        $needle = mb_strtolower(trim($spoken));

        foreach ($keys as $canonical => $key) {
            $words = array_map(static fn (string $word): string => mb_strtolower(trim($word)), explode(',', $this->texts->text(VoiceTextTemplate::KIND_PROMPT, $key, $locale)));

            if (in_array($needle, $words, true)) {
                return $canonical;
            }
        }

        return null;
    }

    private function normalise(string $text): string
    {
        $text = trim(preg_replace('/\s+/u', ' ', $text) ?? $text);

        return rtrim($text, " .!?\t");
    }
}
