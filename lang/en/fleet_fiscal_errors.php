<?php

declare(strict_types=1);

return [
    'fiscal' => [
        'aci_tariff_missing' => 'The ACI tariff per km of the vehicle is missing: enter it on the vehicle or in the ACI tariff table.',
        'co2_missing' => 'The CO2 emissions of the vehicle are missing: they are needed for the assignments before 2025.',
        'purchase_price_missing' => 'The purchase price excluding VAT of the vehicle is missing.',
    ],
    'expense' => [
        'duplicate_reference' => 'The reference :reference is already recorded.',
        'amount_required' => 'Enter the gross amount or the net amount.',
        'amounts_mismatch' => 'Net plus VAT must equal the gross amount.',
        'amounts_negative' => 'Net amount and VAT cannot be negative.',
        'invoice_missing' => 'The supplier invoice does not exist in this company.',
    ],
    'csv' => [
        'empty' => 'The file is empty.',
        'no_rows' => 'The file has no data rows.',
        'missing_column' => 'The column ":column" was not found: map it to a column of the file.',
        'unknown_column' => 'The mapped column ":column" does not exist in the file.',
        'unknown_provider' => 'Unknown provider ":provider".',
        'unreadable' => 'The file cannot be read.',
        'row_date' => 'Invalid date ":value".',
        'row_plate' => 'No vehicle with the plate ":plate".',
        'row_product' => 'Product ":product" is not a fuel or a charge.',
        'row_amount' => 'The amount is missing or not a number.',
    ],
    'fringe' => [
        'period_format' => 'The period must be written YYYY-MM.',
    ],
    'payroll' => [
        'no_benefit' => 'No taxable benefit after the employee contribution.',
        'no_employee' => 'The assignment has no employee: the benefit cannot go to payroll.',
    ],
    'assign' => [
        'employee_required' => 'A vehicle for mixed use must be assigned to an employee.',
        'withholding_negative' => 'The employee contribution cannot be negative.',
        'effective_before_start' => 'The effective date must be after the start of the current assignment (:date).',
    ],
    'pool' => [
        'not_pool' => 'Only a vehicle of the pool can be booked.',
        'end_before_start' => 'The end must be after the start.',
        'overlap' => 'The vehicle is already booked from :from to :to.',
        'cannot_start' => 'A booking that is :status cannot be started.',
        'cannot_complete' => 'A booking that is :status cannot be completed.',
        'cannot_cancel' => 'A booking that is :status cannot be cancelled.',
        'start_odometer_required' => 'Enter the odometer at the start: the booking was never started.',
        'end_odometer_low' => 'The odometer at the return cannot be lower than the one at the start (:start km).',
    ],
];
