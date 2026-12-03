<?php

declare(strict_types=1);

use Modules\OmnichannelMessaging\Application\Services\TemplateRenderer;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Telecom\SmsSegmentCalculator;
use Modules\OmnichannelMessaging\Gateways\Dto\InboundEvent;
use Modules\OmnichannelMessaging\Gateways\SmsGatewayAdapter;
use Modules\OmnichannelMessaging\Gateways\TelegramBotGateway;
use Modules\OmnichannelMessaging\Gateways\WhatsAppCloudApiGateway;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

test('the WhatsApp gateway translates statuses, texts and button replies of Meta', function (): void {
    $payload = ['entry' => [['changes' => [['value' => [
        'statuses' => [
            ['id' => 'wamid.1', 'status' => 'delivered', 'timestamp' => '1790000000', 'recipient_id' => '41791234567'],
            ['id' => 'wamid.2', 'status' => 'failed', 'timestamp' => '1790000001', 'errors' => [['code' => 131026, 'title' => 'Undeliverable']]],
            ['id' => 'wamid.3', 'status' => 'deleted'],
        ],
        'messages' => [
            ['from' => '41791234567', 'id' => 'wamid.4', 'type' => 'text', 'text' => ['body' => 'Ciao'], 'timestamp' => '1790000002'],
            ['from' => '41791234567', 'id' => 'wamid.5', 'type' => 'button', 'button' => ['payload' => 'CONFIRM_APPOINTMENT', 'text' => 'Conferma'], 'context' => ['id' => 'wamid.1']],
            ['from' => '41791234567', 'id' => 'wamid.6', 'type' => 'interactive', 'interactive' => ['button_reply' => ['id' => 'RESCHEDULE_APPOINTMENT', 'title' => 'Sposta']]],
            ['from' => '41791234567', 'id' => 'wamid.7', 'type' => 'image'],
        ],
    ]]]]]];

    $events = (new WhatsAppCloudApiGateway)->parseWebhook(new OmnichannelMessagingAccount, $payload);

    expect($events)->toHaveCount(6)
        ->and($events[0])->toMatchObject(['kind' => InboundEvent::Status, 'externalMessageId' => 'wamid.1', 'status' => DeliveryStatus::Delivered, 'from' => '+41791234567'])
        ->and($events[1]->status)->toBe(DeliveryStatus::Failed)->and($events[1]->failureReason)->toBe('131026 Undeliverable')
        ->and($events[2])->toMatchObject(['kind' => InboundEvent::Message, 'from' => '+41791234567', 'text' => 'Ciao', 'timestamp' => 1790000002])
        ->and($events[3])->toMatchObject(['kind' => InboundEvent::Button, 'buttonId' => 'CONFIRM_APPOINTMENT', 'text' => 'Conferma', 'referencedExternalId' => 'wamid.1'])
        ->and($events[4])->toMatchObject(['kind' => InboundEvent::Button, 'buttonId' => 'RESCHEDULE_APPOINTMENT'])
        ->and($events[5]->text)->toBe('[image]');
});

test('the WhatsApp gateway uses the language subtag Meta approved the template under', function (): void {
    expect(WhatsAppCloudApiGateway::languageOf('it-CH'))->toBe('it')
        ->and(WhatsAppCloudApiGateway::languageOf('de-CH'))->toBe('de')
        ->and(WhatsAppCloudApiGateway::languageOf('fr_CH'))->toBe('fr')
        ->and(WhatsAppCloudApiGateway::languageOf('en'))->toBe('en');
});

test('the Telegram gateway translates texts and callback buttons into the chat of the customer', function (): void {
    $gateway = new TelegramBotGateway;

    $text = $gateway->parseWebhook(new OmnichannelMessagingAccount, ['message' => ['message_id' => 9, 'date' => 1790000000, 'chat' => ['id' => 4242], 'text' => 'Ciao']]);
    $callback = $gateway->parseWebhook(new OmnichannelMessagingAccount, ['callback_query' => ['id' => 'abc', 'data' => 'CONFIRM_ORDER', 'from' => ['id' => 4242], 'message' => ['message_id' => 9, 'chat' => ['id' => 4242]]]]);

    expect($text)->toHaveCount(1)->and($text[0])->toMatchObject(['kind' => InboundEvent::Message, 'from' => '4242', 'text' => 'Ciao', 'externalMessageId' => '9'])
        ->and($callback[0])->toMatchObject(['kind' => InboundEvent::Button, 'buttonId' => 'CONFIRM_ORDER', 'from' => '4242', 'externalMessageId' => 'cb:abc'])
        ->and($gateway->parseWebhook(new OmnichannelMessagingAccount, ['edited_message' => []]))->toBe([]);
});

test('the SMS adapter understands the Twilio form callbacks and the JSON callbacks of the other providers', function (): void {
    $adapter = new SmsGatewayAdapter(new SmsSegmentCalculator);
    $twilio = new OmnichannelMessagingAccount(['channel_type' => ChannelType::SmsTwilio->value]);
    $swisscom = new OmnichannelMessagingAccount(['channel_type' => ChannelType::SmsSwisscom->value]);

    expect($adapter->parseWebhook($twilio, ['MessageSid' => 'SM1', 'MessageStatus' => 'undelivered', 'ErrorCode' => '30003'])[0])->toMatchObject(['kind' => InboundEvent::Status, 'status' => DeliveryStatus::Failed])
        ->and($adapter->parseWebhook($twilio, ['MessageSid' => 'SM1', 'MessageStatus' => 'delivered'])[0]->status)->toBe(DeliveryStatus::Delivered)
        ->and($adapter->parseWebhook($twilio, ['MessageSid' => 'SM2', 'SmsStatus' => 'received', 'From' => '+41791234567', 'Body' => 'STOP'])[0])->toMatchObject(['kind' => InboundEvent::Message, 'text' => 'STOP', 'from' => '+41791234567'])
        ->and($adapter->parseWebhook($twilio, ['MessageSid' => 'SM3', 'MessageStatus' => 'queued']))->toBe([])
        ->and($adapter->parseWebhook($swisscom, ['type' => 'dlr', 'id' => 'X', 'status' => 'DELIVRD'])[0]->status)->toBe(DeliveryStatus::Delivered)
        ->and($adapter->parseWebhook($swisscom, ['type' => 'mo', 'id' => 'Y', 'from' => '+41791234567', 'text' => 'Ja'])[0])->toMatchObject(['kind' => InboundEvent::Message, 'text' => 'Ja'])
        ->and($adapter->parseWebhook($swisscom, ['hello' => 'world']))->toBe([]);

    expect($adapter->channels())->toBe(ChannelType::smsTypes());
});

test('the template renderer fills placeholders, lists them and reports the ones without a value', function (): void {
    $renderer = new TemplateRenderer;
    $template = new ApprovedMessageTemplate(['body_text' => 'Ciao {{1}}, {{2}} il {{ 3 }} e {{1}}', 'body_placeholders_schema' => [
        ['index' => 1, 'key' => 'a', 'source' => 'literal:Anna'],
        ['index' => 2, 'key' => 'b', 'source' => 'entity.number'],
        ['index' => 3, 'key' => 'c', 'source' => 'entity.payment_link'],
    ]]);

    expect($renderer->placeholders($template->body_text))->toBe([1, 2, 3])
        ->and($renderer->render($template->body_text, ['1' => 'Anna', '2' => 'FT-1', '3' => '31.12.2026']))->toBe('Ciao Anna, FT-1 il 31.12.2026 e Anna');

    $values = $renderer->resolveValues($template, null, ['2' => ' FT-9 '], 'https://pay.test/x');

    expect($values)->toBe(['1' => 'Anna', '2' => 'FT-9', '3' => 'https://pay.test/x'])
        ->and($renderer->missing($template, $values))->toBe([])
        ->and($renderer->missing($template, ['1' => 'Anna', '2' => '', '3' => '  ']))->toBe([2, 3])
        ->and($renderer->parameters($template, $values))->toBe(['Anna', 'FT-9', 'https://pay.test/x']);
});
