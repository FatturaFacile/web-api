<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use App\Models\Contact;
use App\Models\EmployeeProfile;
use App\Models\LegalCase;
use App\Models\User;
use Illuminate\Database\Eloquent\Model;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\Projects\Models\Project;

/**
 * Lookup of the ERP records a certified message can be linked to (customer, supplier, employee, legal case, project): existence inside the active company,
 * display label and the search of the entity picker.
 */
final class EntityDirectory
{
    /**
     * @var array<string, string|null>
     */
    private array $userNames = [];

    /**
     * Display name of a user, remembered for the request (a page of messages names the same few people).
     */
    public function userName(?string $id): ?string
    {
        if ($id === null) {
            return null;
        }

        return $this->userNames[$id] ??= User::query()->find($id)?->name;
    }

    public function exists(LinkedEntityType $type, string $id): bool
    {
        return $this->find($type, $id) !== null;
    }

    public function find(LinkedEntityType $type, string $id): ?Model
    {
        return match ($type) {
            LinkedEntityType::Customer, LinkedEntityType::Supplier => Contact::query()->find($id),
            LinkedEntityType::Employee => EmployeeProfile::query()->find($id),
            LinkedEntityType::LegalCase => LegalCase::query()->find($id),
            LinkedEntityType::Project => Project::query()->find($id),
        };
    }

    public function label(LinkedEntityType $type, Model $entity): string
    {
        if ($entity instanceof Contact) {
            $name = trim((string) $entity->company_name);

            return $name !== '' ? $name : trim($entity->first_name.' '.$entity->last_name);
        }

        if ($entity instanceof EmployeeProfile) {
            $user = User::query()->find($entity->user_id);

            return $user !== null ? (string) $user->name : (string) ($entity->job_title ?? $entity->getKey());
        }

        if ($entity instanceof LegalCase) {
            return trim($entity->case_number.' '.$entity->title);
        }

        if ($entity instanceof Project) {
            return trim($entity->project_number.' '.$entity->name);
        }

        return (string) $entity->getKey();
    }

    /**
     * The record a message is linked to, for the list and the detail (first link found, customer and supplier before the others).
     *
     * @return array{type: string, id: string, label: string}|null
     */
    public function linked(CertifiedMessage $message): ?array
    {
        foreach (LinkedEntityType::cases() as $type) {
            $id = $message->getAttribute($type->column());

            if ($id === null) {
                continue;
            }

            $entity = $this->find($type, (string) $id);

            if ($entity !== null) {
                return ['type' => $type->value, 'id' => (string) $id, 'label' => $this->label($type, $entity)];
            }
        }

        return null;
    }

    /**
     * @return list<array{id: string, label: string}>
     */
    public function search(LinkedEntityType $type, string $term, int $limit = 20): array
    {
        $like = '%'.mb_strtolower(trim($term)).'%';

        $query = match ($type) {
            LinkedEntityType::Customer => Contact::query()->where(static fn ($q) => $q->whereNull('type')->orWhere('type', 'not like', '%supplier%')),
            LinkedEntityType::Supplier => Contact::query()->where('type', 'like', '%supplier%'),
            LinkedEntityType::Employee => EmployeeProfile::query(),
            LinkedEntityType::LegalCase => LegalCase::query(),
            LinkedEntityType::Project => Project::query(),
        };

        if (trim($term) !== '') {
            match ($type) {
                LinkedEntityType::Customer, LinkedEntityType::Supplier => $query->where(static function ($q) use ($like): void {
                    $q->whereRaw('LOWER(company_name) LIKE ?', [$like])->orWhereRaw('LOWER(last_name) LIKE ?', [$like])->orWhereRaw('LOWER(vat_number) LIKE ?', [$like]);
                }),
                LinkedEntityType::Employee => $query->whereIn('user_id', User::query()->whereRaw('LOWER(name) LIKE ?', [$like])->pluck('id')->all()),
                LinkedEntityType::LegalCase => $query->where(static function ($q) use ($like): void {
                    $q->whereRaw('LOWER(case_number) LIKE ?', [$like])->orWhereRaw('LOWER(title) LIKE ?', [$like]);
                }),
                LinkedEntityType::Project => $query->where(static function ($q) use ($like): void {
                    $q->whereRaw('LOWER(project_number) LIKE ?', [$like])->orWhereRaw('LOWER(name) LIKE ?', [$like]);
                }),
            };
        }

        $found = [];

        foreach ($query->limit($limit)->get() as $entity) {
            $found[] = ['id' => (string) $entity->getKey(), 'label' => $this->label($type, $entity)];
        }

        return $found;
    }
}
