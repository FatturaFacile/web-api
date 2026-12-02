<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\PortalChatbotFrontendTranslations;
use Database\Seeders\Translations\PortalChatbotKnowledgeData;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Enums\GuardrailStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffPriority;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffTrigger;
use Modules\ConversationalPortalAiBot\Domain\Enums\KnowledgeSourceType;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Enums\SenderType;
use Modules\ConversationalPortalAiBot\Domain\Enums\SessionStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\ToolOutcome;

const PCB_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @param  array<string, mixed>  $array
 * @return list<string>
 */
function pcbFlatKeys(array $array, string $prefix = ''): array
{
    $keys = [];

    foreach ($array as $key => $value) {
        $path = $prefix === '' ? (string) $key : $prefix.'.'.$key;
        $keys = [...$keys, ...(is_array($value) && ! array_is_list($value) ? pcbFlatKeys($value, $path) : [$path])];
    }

    sort($keys);

    return $keys;
}

test('the backend dictionaries of the bot have the same keys in the four languages', function (): void {
    $reference = pcbFlatKeys(require dirname(__DIR__, 3).'/lang/en/portal_chatbot.php');

    foreach (PCB_LOCALES as $locale) {
        expect(pcbFlatKeys(require dirname(__DIR__, 3).'/lang/'.$locale.'/portal_chatbot.php'))->toBe($reference, $locale);
    }
});

test('no text of the bot is empty and every placeholder of the English text exists in the other languages', function (): void {
    $english = require dirname(__DIR__, 3).'/lang/en/portal_chatbot.php';

    foreach (PCB_LOCALES as $locale) {
        $texts = require dirname(__DIR__, 3).'/lang/'.$locale.'/portal_chatbot.php';

        foreach (pcbFlatKeys($texts) as $key) {
            $value = data_get($texts, $key);
            $reference = data_get($english, $key);

            if (is_string($value)) {
                expect(trim($value))->not->toBe('', $locale.' '.$key);

                preg_match_all('/:[a-z_]+/', (string) $reference, $expected);
                preg_match_all('/:[a-z_]+/', $value, $found);
                expect(array_unique($found[0]))->toEqualCanonicalizing(array_unique($expected[0]), $locale.' '.$key);
            }
        }
    }
});

test('every status the tools report has a localized label and a lexicon entry in the four languages', function (): void {
    foreach (PCB_LOCALES as $locale) {
        $texts = require dirname(__DIR__, 3).'/lang/'.$locale.'/portal_chatbot.php';

        foreach (['confirmed', 'processing', 'shipped', 'delivered', 'cancelled', 'completed', 'unpaid', 'partial', 'paid', 'overdue'] as $status) {
            expect($texts['status'])->toHaveKey($status)->and($texts['lexicon']['statuses'][$status][0])->toBe($texts['status'][$status], $locale.' '.$status);
        }
    }
});

test('the starter FAQs come in the four languages with no figure that could be mistaken for a price', function (): void {
    foreach (PortalChatbotKnowledgeData::faqs() as $code => $faq) {
        expect(array_keys($faq['texts']))->toBe(PCB_LOCALES, $code);

        foreach ($faq['texts'] as $text) {
            expect(trim($text['content']))->not->toBe('')->and($text['content'])->not->toMatch('/(CHF|EUR|€|%)/u');
        }
    }
});

test('every enumeration value the API reports has a label in the four languages of the interface', function (): void {
    $enums = [
        'channel' => ChannelType::class, 'role' => PartyRole::class, 'sessionStatus' => SessionStatus::class, 'sender' => SenderType::class, 'guardrail' => GuardrailStatus::class,
        'toolOutcome' => ToolOutcome::class, 'handoffTrigger' => HandoffTrigger::class, 'handoffStatus' => HandoffStatus::class, 'priority' => HandoffPriority::class,
        'card' => CardType::class, 'sourceType' => KnowledgeSourceType::class,
    ];

    foreach (PCB_LOCALES as $locale) {
        $texts = PortalChatbotFrontendTranslations::all($locale);

        foreach ($enums as $group => $enum) {
            foreach ($enum::cases() as $case) {
                expect($texts)->toHaveKey("portalChatbot.{$group}.{$case->value}");
            }
        }
    }
});

test('no key of the interface dictionary is empty and the dictionary does not overlap another seeder', function (): void {
    $keys = array_keys(PortalChatbotFrontendTranslations::definitions());

    foreach (PortalChatbotFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    foreach (glob(dirname(__DIR__, 3).'/database/seeders/Translations/*FrontendTranslations.php') ?: [] as $file) {
        if (str_ends_with($file, 'PortalChatbotFrontendTranslations.php')) {
            continue;
        }

        $class = 'Database\\Seeders\\Translations\\'.basename($file, '.php');

        if (class_exists($class) && method_exists($class, 'definitions')) {
            expect(array_intersect($keys, array_keys($class::definitions())))->toBe([], $class);
        }
    }
});

test('the interface texts are served to the frontend through the translation seeder', function (): void {
    foreach (PCB_LOCALES as $locale) {
        $dictionary = FrontendTranslationSeeder::dictionary($locale);

        expect($dictionary)->toHaveKey('portalChatbot.widget.title')->toHaveKey('NAV.PORTAL_CHATBOT')->toHaveKey('PAGE_TITLE.PORTAL_CHATBOT_CONSOLE');
    }
});
