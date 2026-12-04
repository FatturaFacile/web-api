<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways\Dto;

/**
 * What a gateway has to send: the recipient (E.164 phone, or the chat id on Telegram), the rendered body, and for a template message the external
 * template name, language and ordered body parameters. Buttons are quick replies or links; the PDF travels as a signed temporary URL.
 */
final readonly class OutboundMessage
{
    /**
     * @param  list<string>  $templateParameters  values of {{1}}, {{2}} ... in order
     * @param  list<array{id: string, type: string, label: string, url?: string}>  $buttons
     */
    public function __construct(
        public string $recipient,
        public string $body,
        public ?string $templateName = null,
        public string $languageCode = 'en',
        public array $templateParameters = [],
        public array $buttons = [],
        public ?string $documentUrl = null,
        public ?string $documentFilename = null,
        public ?string $sender = null,
        public ?string $statusCallbackUrl = null,
    ) {}

    public function isTemplate(): bool
    {
        return $this->templateName !== null && $this->templateName !== '';
    }
}
