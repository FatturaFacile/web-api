<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Support;

use App\Models\Contact;
use Illuminate\Database\Eloquent\Model;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;

/**
 * An ERP record a conversation is about (invoice, quote, appointment, ticket, sales order or contact) with the customer behind it and the values the
 * template placeholders can take from it.
 */
final readonly class ResolvedEntity
{
    /**
     * @param  array<string, string>  $values  placeholder source => text
     */
    public function __construct(
        public LinkedEntityType $type,
        public Model $model,
        public ?Contact $contact,
        public ?string $phone,
        public string $label,
        public array $values,
    ) {}

    public function id(): string
    {
        return (string) $this->model->getKey();
    }

    public function contactName(): ?string
    {
        return $this->values['contact.name'] ?? null;
    }

    /**
     * Whether a PDF of the record can be rendered: invoices, quotes and sales orders.
     */
    public function hasDocument(): bool
    {
        return in_array($this->type, [LinkedEntityType::Invoice, LinkedEntityType::Quote, LinkedEntityType::SalesOrder], true);
    }

    public function value(string $source): string
    {
        return $this->values[$source] ?? '';
    }
}
