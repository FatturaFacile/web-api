<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Support;

/** A job order (project) that takes part in the allocation of a period. */
final readonly class JobInfo
{
    public function __construct(
        public string $id,
        public string $number,
        public string $name,
        public ?string $customerId,
        public ?string $managerId,
        public string $status,
        public ?string $type,
    ) {}

    /**
     * @return array{id: string, number: string, name: string, customer_id: string|null, project_manager_id: string|null, status: string, type: string|null}
     */
    public function toArray(): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'name' => $this->name,
            'customer_id' => $this->customerId,
            'project_manager_id' => $this->managerId,
            'status' => $this->status,
            'type' => $this->type,
        ];
    }
}
