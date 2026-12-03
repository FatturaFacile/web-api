<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Appointment;
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Quote;
use App\Models\SalesOrder;
use App\Models\Ticket;
use App\Services\Tenancy\TenantContext;
use Carbon\Carbon;
use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Model;
use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;

/**
 * Loads the ERP record of a conversation inside the active company (a record of another company is simply not found) and prepares the texts the
 * template placeholders take from it: customer name, document number, amount, dates.
 */
final class LinkedEntityResolver
{
    public function __construct(private readonly TenantContext $tenant) {}

    public function resolve(LinkedEntityType $type, string $id): ResolvedEntity
    {
        $model = match ($type) {
            LinkedEntityType::Invoice => Invoice::query()->with('contact')->findOrFail($id),
            LinkedEntityType::Quote => Quote::query()->with('contact')->findOrFail($id),
            LinkedEntityType::SalesOrder => SalesOrder::query()->with('contact')->findOrFail($id),
            LinkedEntityType::Appointment => Appointment::query()->with('contact')->findOrFail($id),
            LinkedEntityType::SupportTicket => Ticket::query()->with('client')->findOrFail($id),
            LinkedEntityType::Contact => Contact::query()->findOrFail($id),
        };

        $contact = match (true) {
            $model instanceof Contact => $model,
            $model instanceof Ticket => $model->client,
            default => $model->getRelationValue('contact'),
        };

        return new ResolvedEntity($type, $model, $contact instanceof Contact ? $contact : null, $contact instanceof Contact ? $contact->phone : null, $this->label($type, $model), $this->values($type, $model, $contact instanceof Contact ? $contact : null));
    }

    private function label(LinkedEntityType $type, Model $model): string
    {
        return match (true) {
            $model instanceof Invoice => (string) $model->invoice_number,
            $model instanceof Quote => (string) $model->quote_number,
            $model instanceof SalesOrder => (string) $model->order_number,
            $model instanceof Appointment => (string) ($model->appointment_number ?: $model->title),
            $model instanceof Ticket => (string) $model->subject,
            $model instanceof Contact => $this->contactName($model),
            default => $type->value,
        };
    }

    /**
     * @return array<string, string>
     */
    private function values(LinkedEntityType $type, Model $model, ?Contact $contact): array
    {
        $values = [
            'tenant.name' => (string) $this->tenant->getTenant()?->name,
            'contact.name' => $contact === null ? '' : $this->contactName($contact),
            'contact.first_name' => (string) ($contact?->first_name ?: $contact?->company_name),
            'entity.number' => $this->label($type, $model),
        ];

        if ($model instanceof Invoice || $model instanceof Quote || $model instanceof SalesOrder) {
            $values['entity.total'] = trim($model->currency.' '.number_format((float) $model->total_gross, 2, '.', "'"));
            $values['entity.date'] = $this->date($model->date);
            $values['entity.due_date'] = $this->date($model instanceof Quote ? $model->valid_until : $model->due_date);
        }

        if ($model instanceof Appointment) {
            $values['entity.title'] = (string) $model->title;
            $values['entity.date'] = $this->date($model->starts_at);
            $values['entity.time'] = $this->time($model->starts_at);
            $values['entity.address'] = (string) $model->address;
        }

        if ($model instanceof Ticket) {
            $values['entity.title'] = (string) $model->subject;
        }

        return $values;
    }

    private function contactName(Contact $contact): string
    {
        return trim((string) ($contact->company_name ?: $contact->first_name.' '.$contact->last_name));
    }

    private function time(mixed $value): string
    {
        $at = $value instanceof CarbonInterface ? $value : (is_string($value) && $value !== '' ? Carbon::parse($value) : null);

        return $at?->format('H:i') ?? '';
    }

    private function date(mixed $value): string
    {
        return $value instanceof CarbonInterface ? $value->format('d.m.Y') : '';
    }
}
