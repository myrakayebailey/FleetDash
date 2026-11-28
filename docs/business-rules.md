FleetDash — Business Rules

## 1. Reservation Management
### BR-001: Reservation Submission
A passenger can submit a transportation request by providing:
    - Pickup location
    - Destination
    - Requested pickup date and time
    - Passenger count

### BR-002: Initial Reservation Status
Newly submitted reservations must be assigned a Pending status.

### BR-003: Dispatcher Approval
A reservation must be reviewed and approved by a dispatcher before transportation is confirmed.

### BR-004: Scheduling Evaluation
The system must evaluate:
    - Vehicle capacity
    - Driver availability
    - Vehicle availability
    - Scheduling conflicts
    - Vehicle repositioning requirements

### BR-005: Assignment Recommendations
The system should recommend suitable vehicle and driver assignments to the dispatcher.

### BR-006: Approval Validation
The system must revalidate resource availability when a dispatcher approves a reservation to prevent conflicting assignments.

### BR-007: Cancellation and Resource Release
When an approved reservation is cancelled, its associated trip must be marked as cancelled, and its assigned vehicle and driver must be released for furture scheduling. The canceled trip record must be retained.

## 2. Dispatcher Responsibilities
- Dispatchers review pending reservations.
- Dispatchers review scheduling recommendations.
- Dispatchers approve or reject reservations.

### BR-008: Dispatcher-Initiated Cancellation
A dispatcher can cancel an approved reservation when operational circumstancces prevent the scheduled trip from taking place.
When this occurs:
- The resercation must be marked 'Cancelled.'
- The associated trip must be marked 'Cancelled.'
- Assigned vehicle and driver resources must be released.
- The cancellation reason must be recorded.
- The cancelled trip record must be retained for historical purposes.

## 3. Trip Management
- A reservation represents a passenger’s transportation request.
- A trip represents the actual scheduled transportation.
- Reservations and trips are separate domain concepts.

## 4. Trip Lifecycle
A trip represents the actual scheduled transportation associated with an approved reservation.

### Trip Statuses
| Status | Description |
|---|---|
| `Scheduled` | Trip has been approved and is awaiting pickup. |
| `InProgress` | Passenger transportation has started. |
| `Completed` | Passenger transportation has finished. |
| `Cancelled` | Trip will not take place. |

### BR-009: Trip Creation
An approved reservation must have an associated scheduled trip.

### BR-010: Trip Progression
A scheduled trip can transition to `InProgress` when transportation begins.

### BR-011: Trip Completion
An in-progress trip can transition to `Completed` when transportation ends.

### BR-012: Trip Cancellation
A scheduled trip can be cancelled when its associated reservation is cancelled or operational circumstances prevent transportation.

### BR-013: Historical Records
Completed and cancelled trips must be retained for historical reporting.

## 5. Vehicle and Driver Assignments

### BR-014: Multiple Daily Assignments
A vehicle or driver may be assigned to multiple trips on the same day, provided scheduling requirements are satisfied.

### BR-015: Scheduling Conflicts
A vehicle or driver cannot be assigned to trips with overlapping schedules.

### BR-016: Repositioning Time
The system must account for the time required for a vehicle to travel from the previous trip's drop-off location to its next pickup location.

### BR-017: Scheduling Buffer
The system must enforce a configurable 15-minute scheduling buffer between trips, in addition to required repositioning time.

## 6. Vehicle Capacity

### BR-018: Passenger Capacity
A vehicle must have sufficient passenger capacity to accommodate the passenger count of a reservation.

### BR-019: Capacity Validation
The system must exclude vehicles that cannot accommodate the requested passenger count from scheduling recommendations.

## 7. Driver Availability

### BR-020: Defined Driver Shifts
Each driver must have a defined work shift with a start time and end time.

### BR-021: Shift Validation
A driver can only be assigned to a trip if the trip's scheduled duration fits within the driver's defined shift.

### BR-022: Driver Scheduling Conflicts
A driver cannot be assigned to multiple overlapping trips.

### BR-023: Repositioning and Buffer
Driver scheduling must account for the required time between trips, including the configured scheduling buffer.

## 8. Vehicle Availability

### BR-024: Vehicle Operational Status
Each vehicle must have an operational status indicating whether it is available for scheduling or unavailable due to operational circumstances.

### BR-025: Vehicle Eligibility
Only active, operational vehicles can be considered for scheduling recommendations.

### BR-026: Vehicle Scheduling Conflicts
A vehicle cannot be assigned to overlapping trips or trips that it cannot physically reach in time.

### BR-027: Maintenance and Out-of-Service Vehicles
Vehicles undergoing maintenance or otherwise designated out of service must be excluded from scheduling recommendations.

## 9. Dispatcher Assignment Overrides

### BR-028: Manual Assignment Selection
Dispatchers may manually select a different eligible driver or vehicle instead of accepting the system's recommended assignment.

### BR-029: Assignment Validation
All manually selected assignments must pass the same scheduling validation checks as system-generated recommendations.

### BR-030: Override Restrictions
Dispatchers cannot assign:
- Drivers outside their defined work shifts.
- Drivers with conflicting trip assignments.
- Vehicles that are inactive or out of service.
- Vehicles with conflicting trip assignments.
- Vehicles that cannot reach the next pickup location in time.

### BR-031: Assignment History
The system should retain the final driver and vehicle assignment and record when a dispatcher overrides the system recommendation.

## 10. Scheduling Availability and Exceptions

### BR-032: No Suitable Assignment
If the scheduling engine cannot identify an eligible vehicle and driver combination, the reservation must remain in `Pending` status.

### BR-033: Dispatcher Notification
The system must notify the dispatcher when a pending reservation has no suitable assignment available.

### BR-034: Dispatcher Resolution
The dispatcher is responsible for reviewing reservations without suitable assignments and determining the appropriate next action.

### BR-035: Scheduling Reevaluation
Pending reservations may be reevaluated when vehicle or driver availability changes.

### BR-036: Approval Requires Valid Assignment
A dispatcher cannot approve a reservation unless an eligible vehicle and driver have been assigned.

The assignment must pass all mandatory scheduling validation checks, including:
- Vehicle passenger capacity.
- Vehicle operational status.
- Driver shift availability.
- Vehicle and driver scheduling conflicts.
- Vehicle repositioning requirements.
- Required scheduling buffer.

### BR-037: Recurring Driver Shifts
Driver availability must be defined using recurring weekly work schedules.

Each shift must specify:
- Day of the week
- Shift start time
- Shift end time

The scheduling engine must use the applicable shift when evaluating driver availability for a requested trip.

## 11. Passenger Access

### BR-038: Guest Reervations
Passengers must be able to submit transportation requests without creating an account or logging into the application.

### BR-039: Reservation Modifications
Passengers cannot directly modify submitted reservations. Modification requests must be handled by a dispatcher.

Open Questions
- What happens when a dispatcher rejects a reservation?
- Can passengers cancel pending or approved reservations?
- Can dispatchers manually override scheduling recommendations?
- Can a reservation be reassigned after approval?
