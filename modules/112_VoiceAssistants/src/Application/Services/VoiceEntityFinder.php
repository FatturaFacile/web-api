<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Models\Contact;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Modules\CRM\Models\Lead;
use Modules\Inventory\Models\StockItem;
use Modules\Projects\Models\Project;
use Modules\ServiceManagement\Enums\TicketStatus;
use Modules\ServiceManagement\Models\Ticket;

/**
 * Finds the records a spoken name or code points to. A speaker never gives an exact string, so the lookups are case insensitive, ignore spaces and
 * punctuation in codes and return every candidate, which the intent then accepts, refuses or asks to disambiguate. Only dialect agnostic SQL.
 */
final class VoiceEntityFinder
{
    private const int LIMIT = 6;

    /**
     * Projects (job orders) that still accept work, by project number or by name, then by the customer they belong to.
     *
     * @return Collection<int, Project>
     */
    public function openProjects(string $query): Collection
    {
        $needle = $this->like($query);
        $code = $this->code($query);

        $byCode = $this->openProjectQuery()->get()->filter(fn (Project $project): bool => $code !== '' && $this->code((string) $project->project_number) === $code)->values();

        if ($byCode->isNotEmpty()) {
            return $byCode;
        }

        $byName = $this->openProjectQuery()->whereRaw('LOWER(name) LIKE ?', [$needle])->limit(self::LIMIT)->get();

        if ($byName->isNotEmpty()) {
            return $byName;
        }

        $contactIds = $this->contactQuery($query)->limit(self::LIMIT)->pluck('id');

        return $contactIds->isEmpty() ? new Collection : $this->openProjectQuery()->whereIn('contact_id', $contactIds)->limit(self::LIMIT)->get();
    }

    /**
     * @return Collection<int, Contact>
     */
    public function contacts(string $query): Collection
    {
        return $this->contactQuery($query)->limit(self::LIMIT)->get();
    }

    /**
     * @return Collection<int, Lead>
     */
    public function leads(string $query): Collection
    {
        $needle = $this->like($query);

        return Lead::query()
            ->where(static function (Builder $builder) use ($needle): void {
                $builder->whereRaw('LOWER(company_name) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(first_name) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(last_name) LIKE ?', [$needle])
                    ->orWhereRaw("LOWER(COALESCE(first_name, '') || ' ' || COALESCE(last_name, '')) LIKE ?", [$needle]);
            })
            ->limit(self::LIMIT)
            ->get();
    }

    /**
     * Service tickets that are not resolved or closed, by number, by subject or by customer.
     *
     * @return Collection<int, Ticket>
     */
    public function activeTickets(string $query): Collection
    {
        $needle = $this->like($query);
        $code = $this->code($query);
        $active = TicketStatus::activeValues();

        $byNumber = Ticket::query()->whereIn('status', $active)->get()
            ->filter(fn (Ticket $ticket): bool => $code !== '' && $this->code((string) $ticket->ticket_number) === $code)->values();

        if ($byNumber->isNotEmpty()) {
            return $byNumber;
        }

        $bySubject = Ticket::query()->whereIn('status', $active)->whereRaw('LOWER(subject) LIKE ?', [$needle])->orderByDesc('updated_at')->limit(self::LIMIT)->get();

        if ($bySubject->isNotEmpty()) {
            return $bySubject;
        }

        $contactIds = $this->contactQuery($query)->limit(self::LIMIT)->pluck('id');

        return $contactIds->isEmpty() ? new Collection : Ticket::query()->whereIn('status', $active)->whereIn('customer_id', $contactIds)->orderByDesc('updated_at')->limit(self::LIMIT)->get();
    }

    /**
     * Stock items by SKU or barcode (exact, ignoring spaces) and then by name.
     *
     * @return Collection<int, StockItem>
     */
    public function stockItems(string $query): Collection
    {
        $code = $this->code($query);

        if ($code !== '') {
            $exact = StockItem::query()->where('is_active', true)->get()->filter(fn (StockItem $item): bool => $this->code((string) $item->sku) === $code
                || $this->code((string) $item->barcode_ean13) === $code
                || $this->code((string) $item->barcode_custom) === $code)->values();

            if ($exact->isNotEmpty()) {
                return $exact;
            }
        }

        return StockItem::query()->where('is_active', true)->whereRaw('LOWER(name) LIKE ?', [$this->like($query)])->orderBy('name')->limit(self::LIMIT)->get();
    }

    /**
     * @return Builder<Contact>
     */
    private function contactQuery(string $query): Builder
    {
        $needle = $this->like($query);

        return Contact::query()->where(static function (Builder $builder) use ($needle): void {
            $builder->whereRaw('LOWER(company_name) LIKE ?', [$needle])
                ->orWhereRaw('LOWER(last_name) LIKE ?', [$needle])
                ->orWhereRaw('LOWER(first_name) LIKE ?', [$needle])
                ->orWhereRaw("LOWER(COALESCE(first_name, '') || ' ' || COALESCE(last_name, '')) LIKE ?", [$needle]);
        });
    }

    /**
     * @return Builder<Project>
     */
    private function openProjectQuery(): Builder
    {
        return Project::query()->whereNotIn('status', ['closed', 'cancelled']);
    }

    private function like(string $query): string
    {
        $clean = mb_strtolower(trim(preg_replace('/\s+/', ' ', $query) ?? $query));

        return '%'.str_replace(['%', '_'], '', $clean).'%';
    }

    private function code(string $value): string
    {
        return mb_strtolower(preg_replace('/[^0-9A-Za-z]+/', '', $value) ?? '');
    }
}
