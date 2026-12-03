<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Models\VoiceTextTemplate;

/**
 * Turns the text keys of an intent result into the plain text and the SSML of an answer. The wording comes from the database templates; the numbers,
 * amounts and digit strings are formatted here with the pauses and the say-as hints that make them intelligible on a speaker.
 */
final class VoiceSpeechRenderer
{
    public function __construct(private readonly VoiceTextRepository $texts) {}

    /**
     * @param  list<array{0: string, 1: array<string, mixed>}>  $parts
     * @return array{plain: string, ssml: string}
     */
    public function render(array $parts, VoiceLocale $locale): array
    {
        $plain = [];
        $ssml = [];

        foreach ($parts as [$key, $params]) {
            $template = $this->texts->text(VoiceTextTemplate::KIND_SPOKEN, $key, $locale);
            $plain[] = $this->substitute($template, $params, $locale, false);
            $ssml[] = '<s>'.$this->substitute($template, $params, $locale, true).'</s>';
        }

        return [
            'plain' => trim(implode(' ', $plain)),
            'ssml' => '<speak>'.implode('<break time="350ms"/>', $ssml).'</speak>',
        ];
    }

    /**
     * One text key rendered on its own (a prompt, an error).
     *
     * @param  array<string, mixed>  $params
     * @return array{plain: string, ssml: string}
     */
    public function renderKey(string $key, VoiceLocale $locale, array $params = []): array
    {
        return $this->render([[$key, $params]], $locale);
    }

    public function formatMoney(float|int $amount, string $currency, VoiceLocale $locale): string
    {
        [$thousands, $decimal] = $this->separators($locale);

        return strtoupper($currency).' '.number_format((float) $amount, 2, $decimal, $thousands);
    }

    public function formatNumber(float|int $value, VoiceLocale $locale, int $decimals = 0): string
    {
        [$thousands, $decimal] = $this->separators($locale);

        return number_format((float) $value, $decimals, $decimal, $thousands);
    }

    /**
     * @param  array<string, mixed>  $params
     */
    private function substitute(string $template, array $params, VoiceLocale $locale, bool $ssml): string
    {
        $parts = preg_split('/(:[a-z][a-z0-9_]*)/', $template, -1, PREG_SPLIT_DELIM_CAPTURE | PREG_SPLIT_NO_EMPTY) ?: [];
        $out = '';

        foreach ($parts as $part) {
            if ($part[0] === ':' && strlen($part) > 1 && array_key_exists(substr($part, 1), $params)) {
                $out .= $this->value($params[substr($part, 1)], $locale, $ssml);

                continue;
            }

            $out .= $ssml ? $this->escape($part) : $part;
        }

        return $out;
    }

    private function value(mixed $value, VoiceLocale $locale, bool $ssml): string
    {
        if ($value instanceof SpokenValue) {
            return $ssml ? $this->ssmlOf($value, $locale) : $this->plainOf($value, $locale);
        }

        $text = is_bool($value) ? ($value ? '1' : '0') : (is_scalar($value) ? (string) $value : '');

        return $ssml ? $this->escape($text) : $text;
    }

    private function plainOf(SpokenValue $value, VoiceLocale $locale): string
    {
        return match ($value->kind) {
            SpokenValue::KIND_MONEY => $this->formatMoney((float) $value->value, (string) $value->currency, $locale),
            SpokenValue::KIND_NUMBER => $this->formatNumber((float) $value->value, $locale, is_float($value->value) && floor($value->value) !== $value->value ? 2 : 0),
            SpokenValue::KIND_TIME => $this->clock((int) $value->value),
            default => (string) $value->value,
        };
    }

    private function ssmlOf(SpokenValue $value, VoiceLocale $locale): string
    {
        return match ($value->kind) {
            SpokenValue::KIND_MONEY => $this->spokenMoney((float) $value->value, (string) $value->currency, $locale),
            SpokenValue::KIND_NUMBER => '<say-as interpret-as="cardinal">'.(int) round((float) $value->value).'</say-as>',
            SpokenValue::KIND_DIGITS => '<say-as interpret-as="characters">'.$this->escape((string) $value->value).'</say-as>',
            SpokenValue::KIND_TIME => $this->spokenTime((int) $value->value, $locale),
            default => $this->escape((string) $value->value),
        };
    }

    private function spokenMoney(float $amount, string $currency, VoiceLocale $locale): string
    {
        $negative = $amount < 0;
        $absolute = abs($amount);
        $units = (int) floor($absolute);
        $cents = (int) round(($absolute - $units) * 100);

        if ($cents === 100) {
            $units++;
            $cents = 0;
        }

        $unitWord = $this->escape($this->texts->text(VoiceTextTemplate::KIND_SPOKEN, 'money.'.$currency, $locale));
        $minus = $negative ? $this->escape($this->texts->text(VoiceTextTemplate::KIND_SPOKEN, 'money.minus', $locale)).' ' : '';
        $spoken = $minus.'<say-as interpret-as="cardinal">'.$units.'</say-as> '.$unitWord;

        if ($cents > 0) {
            $and = $this->escape($this->texts->text(VoiceTextTemplate::KIND_SPOKEN, 'money.and', $locale));
            $spoken .= '<break time="150ms"/> '.$and.' <say-as interpret-as="cardinal">'.$cents.'</say-as>';
        }

        return '<prosody rate="95%">'.$spoken.'</prosody>';
    }

    private function spokenTime(int $minutes, VoiceLocale $locale): string
    {
        $hours = intdiv($minutes, 60);
        $rest = $minutes % 60;
        $hourWord = $this->escape($this->texts->text(VoiceTextTemplate::KIND_SPOKEN, 'time.hours', $locale));
        $minuteWord = $this->escape($this->texts->text(VoiceTextTemplate::KIND_SPOKEN, 'time.minutes', $locale));
        $spoken = [];

        if ($hours > 0) {
            $spoken[] = '<say-as interpret-as="cardinal">'.$hours.'</say-as> '.$hourWord;
        }

        if ($rest > 0 || $hours === 0) {
            $spoken[] = '<say-as interpret-as="cardinal">'.$rest.'</say-as> '.$minuteWord;
        }

        return implode(' ', $spoken);
    }

    private function clock(int $minutes): string
    {
        return sprintf('%d:%02d', intdiv($minutes, 60), $minutes % 60);
    }

    /**
     * @return array{0: string, 1: string} thousands and decimal separator
     */
    private function separators(VoiceLocale $locale): array
    {
        return match ($locale) {
            VoiceLocale::ItalianItaly => ['.', ','],
            VoiceLocale::EnglishUnitedStates => [',', '.'],
            default => ["'", '.'],
        };
    }

    private function escape(string $text): string
    {
        return htmlspecialchars($text, ENT_XML1 | ENT_QUOTES, 'UTF-8');
    }
}
