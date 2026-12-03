<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Commands;

use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;

/**
 * Send an approved template to the customer of an ERP record, optionally with the PDF of the record and its payment link.
 */
final readonly class DispatchOmnichannelTemplateMessageCommand
{
    /**
     * @param  array<int|string, mixed>  $variables  values of {{1}}, {{2}} ... that override the ones taken from the record
     */
    public function __construct(
        public string $templateId,
        public LinkedEntityType $entityType,
        public string $entityId,
        public ?string $recipientPhone = null,
        public ?string $accountId = null,
        public array $variables = [],
        public bool $attachPdf = false,
        public bool $includePaymentLink = false,
        public ?string $userId = null,
    ) {}
}
