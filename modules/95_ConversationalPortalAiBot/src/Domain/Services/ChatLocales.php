<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Services;

/**
 * The five locales of the bot (it-CH, de-CH, fr-CH, en, it-IT), their base language for the backend dictionaries, and a light language detector for the
 * first message of a conversation (stop-word voting; ties keep the preferred language).
 */
final class ChatLocales
{
    public const array SUPPORTED = ['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'];

    /**
     * @var array<string, list<string>>
     */
    private const array STOPWORDS = [
        'it' => ['il', 'lo', 'la', 'gli', 'che', 'non', 'per', 'con', 'una', 'sono', 'vorrei', 'ho', 'mio', 'mia', 'ordine', 'fattura', 'quando', 'dove', 'come', 'buongiorno', 'grazie', 'ciao', 'del', 'della', 'posso', 'avere'],
        'de' => ['der', 'die', 'das', 'und', 'ich', 'nicht', 'mit', 'ein', 'eine', 'ist', 'wie', 'wo', 'wann', 'meine', 'mein', 'bestellung', 'rechnung', 'guten', 'danke', 'hallo', 'kann', 'möchte', 'habe'],
        'fr' => ['le', 'la', 'les', 'des', 'une', 'est', 'pas', 'pour', 'avec', 'je', 'ma', 'mon', 'mes', 'commande', 'facture', 'bonjour', 'merci', 'quand', 'où', 'comment', 'voudrais', 'puis', 'ai'],
        'en' => ['the', 'and', 'is', 'are', 'my', 'order', 'invoice', 'where', 'when', 'how', 'hello', 'thanks', 'please', 'can', 'could', 'would', 'have', 'want', 'with', 'what'],
    ];

    public static function base(string $locale): string
    {
        return strtolower(substr($locale, 0, 2));
    }

    public static function isSupported(string $locale): bool
    {
        return in_array($locale, self::SUPPORTED, true);
    }

    /**
     * Regional locale for a base language, keeping the preferred one when it speaks that language.
     */
    public static function regional(string $base, string $preferred = 'en'): string
    {
        if (self::base($preferred) === $base && self::isSupported($preferred)) {
            return $preferred;
        }

        return match ($base) {
            'it' => 'it-CH',
            'de' => 'de-CH',
            'fr' => 'fr-CH',
            default => 'en',
        };
    }

    /**
     * Base language of a text (it, de, fr, en); the base of the preferred locale when no word of any list appears or two languages tie.
     */
    public static function detect(string $text, string $preferred = 'en'): string
    {
        $words = preg_split('/[^\p{L}]+/u', mb_strtolower($text), -1, PREG_SPLIT_NO_EMPTY) ?: [];
        $scores = [];

        foreach (self::STOPWORDS as $base => $list) {
            $scores[$base] = count(array_intersect($words, $list));
        }

        arsort($scores);
        $top = array_key_first($scores);
        $best = $scores[$top];
        $tied = count(array_filter($scores, static fn (int $score): bool => $score === $best)) > 1;

        return $best === 0 || $tied ? self::base($preferred) : (string) $top;
    }
}
